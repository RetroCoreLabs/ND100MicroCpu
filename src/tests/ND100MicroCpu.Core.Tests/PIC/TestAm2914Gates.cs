//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core;
using ND100MicroCpu.Core.AMD;
using static ND100MicroCpu.Core.AMD.Am2914;

namespace ND100MicroCpu.Core.Tests.PIC
{
    /// <summary>
    /// The outputs of the Am2914 that join several chips, against figure 2 and the pin descriptions of the datasheet
    /// (Advanced Micro Devices, AIS-WCP-2300-01/87), and the fence of the two chips of an ND-100 against a plain description of it:
    /// one number from 0 to 15, and every request at or above it asks.
    /// </summary>
    public class TestAm2914Gates
    {
        /// <summary>
        /// Every combination of Interrupt Disable, the Lowest Group Enabled flip-flop, a request at or above the status register
        /// and the interrupt request enable flip-flop.
        /// </summary>
        [Test]
        public void Outputs_FollowFigure2(
            [Values] bool interruptDisablePin, [Values] bool groupSignal, [Values] bool request, [Values] bool enabled)
        {
            Am2914 chip = new Am2914();
            chip.Input_GroupEnable = groupSignal;
            chip.LatchStatusBus(0);
            chip.ExecuteInstruction(Am2914Instruction.LDSTA);
            chip.ExecuteInstruction(enabled ? Am2914Instruction.ENIN : Am2914Instruction.DISIN);
            if (request) chip.SetInterrupPIN(4);
            chip.Input_InterruptDisable = interruptDisablePin;

            bool interruptDisabled = !interruptDisablePin;
            bool lowestGroup = !groupSignal;

            Assert.Multiple(() =>
            {
                Assert.That(chip.Output_InterruptRequest, Is.EqualTo(!(request && enabled && !interruptDisabled)), "/IR");
                Assert.That(chip.Output_RippleDisable, Is.EqualTo(!(interruptDisabled || lowestGroup || request)), "/RD");
                Assert.That(chip.Output_ParallelDisable, Is.EqualTo(lowestGroup || request), "PD");
                Assert.That(chip.VectorPins, Is.EqualTo(request && !interruptDisabled ? 4 : 0), "V");
            });
        }

        /// <summary>
        /// A request below the status register counts as no request on all outputs.
        /// </summary>
        [TestCase(3, 4, false)]
        [TestCase(4, 4, true)]
        [TestCase(7, 4, true)]
        [TestCase(0, 0, true)]
        public void Request_NeedsVectorAtOrAboveStatus(int pin, int status, bool asks)
        {
            Am2914 chip = new Am2914();
            chip.LatchStatusBus((byte)status);
            chip.ExecuteInstruction(Am2914Instruction.LDSTA);
            chip.SetInterrupPIN(pin);

            Assert.That(chip.Output_InterruptRequest, Is.EqualTo(!asks));
        }

        /// <summary>
        /// Group Advance Send is LOW only in Read Vector, and only for vector 7.
        /// </summary>
        [Test]
        public void GroupAdvanceSend_IsLowOnlyForVectorSeven([Range(0, 7)] int pin, [Values] Am2914Instruction instruction)
        {
            Am2914 chip = new Am2914();
            chip.SetInterrupPIN(pin);

            Assert.That(chip.CalculateGAS(instruction), Is.EqualTo(!(pin == 7 && instruction == Am2914Instruction.RDVC)));
        }

        /// <summary>
        /// Master Clear: status 0 in the low group, so the status word is 10 octal.
        /// </summary>
        [Test]
        public void MasterClear_PutsTheFenceAtTheBottom()
        {
            InterruptSubSystem pic = new InterruptSubSystem();
            pic.ExecuteLoadStatus(21);
            pic.Exec(Am2914Instruction.MCLR);

            Assert.That(pic.ExecuteReadStatus(), Is.EqualTo(8));
        }

        /// <summary>
        /// The status word read is the one loaded, for every fence. The micro code saves and restores the fence this way (TAPID, TAIIC).
        /// </summary>
        [Test]
        public void StatusWord_ReadsBackAsLoaded([Range(0, 15)] int fence)
        {
            InterruptSubSystem pic = new InterruptSubSystem();
            pic.ExecuteLoadStatus(StatusWord(fence));

            Assert.That(pic.ExecuteReadStatus(), Is.EqualTo(StatusWord(fence)));
        }

        /// <summary>
        /// One request and one fence: it asks at or above the fence, and its vector is its number.
        /// </summary>
        [Test]
        public void LoneRequest_AsksAtOrAboveTheFence([Range(0, 15)] int fence)
        {
            for (int pin = 0; pin < 16; pin++)
            {
                InterruptSubSystem pic = new InterruptSubSystem();
                pic.ExecuteLoadStatus(StatusWord(fence));
                pic.SetInterruptPIN(pin);

                Assert.That(pic.ReadInterruptRequestPin, Is.EqualTo(pin < fence), $"request {pin}");
                if (pin >= fence) Assert.That(pic.ExecuteReadVector(), Is.EqualTo(pin));
            }
        }

        /// <summary>
        /// Reading a vector moves the fence to the number above it, also from 7 to 8 over the border between the chips.
        /// After 15 nothing asks until the fence is loaded again.
        /// </summary>
        [Test]
        public void ReadVector_MovesTheFenceAboveTheRequest([Range(0, 15)] int taken)
        {
            for (int pin = 0; pin < 16; pin++)
            {
                InterruptSubSystem pic = new InterruptSubSystem();
                pic.SetInterruptPIN(taken);
                Assert.That(pic.ExecuteReadVector(), Is.EqualTo(taken));

                pic.LatchMaskBus(0xFFFF);
                pic.Exec(Am2914Instruction.CLRMB);
                pic.SetInterruptPIN(pin);

                Assert.That(pic.ReadInterruptRequestPin, Is.EqualTo(pin <= taken), $"request {pin}");
                if (taken < 15) Assert.That(pic.ExecuteReadStatus(), Is.EqualTo(StatusWord(taken + 1)));

                if (taken == 15)
                {
                    pic.ExecuteLoadStatus(StatusWord(0));
                    Assert.That(pic.ReadInterruptRequestPin, Is.False, "the fence is down again");
                }
            }
        }

        /// <summary>
        /// Clear Last Vector clears the request in the chip that gave the vector, and the same pin of the other chip stays.
        /// </summary>
        [TestCase(2, 10)]
        public void ClearLastVector_ClearsOnlyTheRequestThatWasRead(int low, int high)
        {
            InterruptSubSystem pic = new InterruptSubSystem();
            pic.SetInterruptPIN(low);
            pic.SetInterruptPIN(high);

            Assert.That(pic.ExecuteReadVector(), Is.EqualTo(high));
            pic.Exec(Am2914Instruction.CLRVC);

            Assert.That((ushort)~pic.ReadInterruptDetect(), Is.EqualTo(1 << low));
        }

        /// <summary>
        /// The word the micro code loads for a fence: three status bits, and Group Enable LOW for the group the fence lies in.
        /// </summary>
        static ushort StatusWord(int fence)
        {
            return (ushort)((fence & 7) | (fence < 8 ? 1 << 3 : 1 << 4));
        }
    }
}
