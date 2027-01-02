//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core.Common;
using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core.Tests.NDBusTests
{
    /// <summary>
    /// The operator panel as a program sees it through TRR PANC and TRA PANS (ND-06.015.02 section 9.4).
    /// </summary>
    [TestFixture(CPUType.ND110)]
    [TestFixture(CPUType.ND120)]
    public class TestPanel
    {
        private const ushort TraPans = 0xD000;  // 150000 octal
        private const ushort TrrPanc = 0xD040;  // 150100
        private const ushort Read = 0x2000;     // bit 13
        private const ushort LowSeconds = 0x400, HighSeconds = 0x500, LowDays = 0x600, HighDays = 0x700;

        private const int NotFull = 0x4000, WasRead = 0x2000, Ready = 0x1000;
        private const int WithoutPresent = 0x7FFF;
        private const int SecondInTicks = 50 * 10550 * 4;

        private readonly CPUType _type;
        private CPU _cpu = null!;
        private ushort _program;

        public TestPanel(CPUType type)
        {
            _type = type;
        }

        [SetUp]
        public void SetUp()
        {
            Logger.SetDestination(Logger.LogDestination.Disabled);
            Utils.DisableLog = true;
            _cpu = new CPU(null, _type);
            for (int i = 0; i < 700_000; i++) _cpu.TickCpu();
            _program = 0x100;
        }

        private int Run(ushort instruction, int a)
        {
            _cpu.memory.WritePhysicalMemory(_program, instruction);
            _cpu.WriteALURegister(RegisterEnum.A, (ushort)a);
            _cpu.UnitTest_FetchAndExecute(_program++);
            return _cpu.ReadALURegister(RegisterEnum.A) & 0xFFFF;
        }

        private int Command(int command)
        {
            Run(TrrPanc, command);
            return Run(TraPans, 0) & WithoutPresent;
        }

        private void Set(int halfDays, int seconds)
        {
            Command(LowSeconds | (seconds & 0xFF));
            Command(HighSeconds | (seconds >> 8));
            Command(LowDays | (halfDays & 0xFF));
            Command(HighDays | (halfDays >> 8));
        }

        private (int HalfDays, int Seconds) Get()
        {
            int seconds = Command(Read | LowSeconds) & 0xFF;
            seconds |= (Command(Read | HighSeconds) & 0xFF) << 8;
            int days = Command(Read | LowDays) & 0xFF;
            days |= (Command(Read | HighDays) & 0xFF) << 8;
            return (days, seconds);
        }

        [Test]
        public void Buffer_HasRoom_BeforeTheFirstCommand()
        {
            Assert.That(Run(TraPans, 0) & NotFull, Is.EqualTo(NotFull));
        }

        [Test]
        public void Write_GivesItsDataBack_AndReadingTheStatusClearsReady()
        {
            Assert.That(Command(HighSeconds | 0x5A), Is.EqualTo(NotFull | Ready | HighSeconds | 0x5A));
            Assert.That(Run(TraPans, 0) & WithoutPresent, Is.EqualTo(NotFull | HighSeconds | 0x5A));
        }

        [Test]
        public void Calendar_GivesBackWhatWasSet()
        {
            Set(0x2345, 0x1234);
            Assert.That(Get(), Is.EqualTo((0x2345, 0x1234)));
            Assert.That(Command(Read | HighDays), Is.EqualTo(NotFull | WasRead | Ready | HighDays | 0x23));
        }

        [Test]
        public void Calendar_Runs_AndGoesToTheNextHalfDay()
        {
            Set(100, 12 * 60 * 60 - 1);
            for (int i = 0; i <= SecondInTicks; i++) _cpu.TickCpu();
            Assert.That(Get(), Is.EqualTo((101, 0)));
        }

        [Test]
        public void ClockTick_DoesNotTakeTheAnswerAway()
        {
            Run(TrrPanc, Read | HighDays);
            for (int i = 0; i < 50_000; i++) _cpu.TickCpu();
            Assert.That(Run(TraPans, 0) & Ready, Is.EqualTo(Ready));
        }

        // Active levels is a command byte with two bytes of data; the commands after it must still be seen as commands.
        // The micro code sends it from the operator routine, which a stopped machine runs at every clock tick.
        [Test]
        public void DisplayCommands_OfTheMicroCode_DoNotDisturbTheProgram()
        {
            _cpu.UnitTest_SetStop(true);
            for (int i = 0; i < 200_000; i++) _cpu.TickCpu();
            Assert.That(Command(HighSeconds | 0x11), Is.EqualTo(NotFull | Ready | HighSeconds | 0x11));
        }
    }
}
