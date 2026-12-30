//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using static ND100MicroCpu.Core.Enums;

namespace ND100MicroCpu.Core
{
    /// <summary>
    /// The request flip-flops of the ND-100 operator panel and clock, and the encoder that turns the
    /// most urgent one into the number the micro program is sent to (3760 octal + number).
    /// </summary>
    /// <remarks>
    /// The numbers are the order of the jump table at 3760-3767 in the ND-100 micro code. The
    /// priority (master clear, restart, continue, load, panel request, clock, stop), and what sets
    /// and clears each flip-flop, are read from the gates of the ND-120 decoder gate array (sheet
    /// DECODE_DGA_POW). The ND-100 card itself has not been read; its micro code agrees where it can
    /// be seen: the restart routine clears its own request with the clear-clock command (001736).
    /// </remarks>
    public class Nd100Panel
    {
        bool masterClear;
        bool restart;
        bool continueRun;
        bool load;
        bool clock;

        /// <summary>
        /// Presses the master clear button, or powers the machine up. Clears every other request.
        /// </summary>
        public void MasterClear()
        {
            masterClear = true;
            restart = continueRun = load = clock = false;
        }

        /// <summary>
        /// Presses the restart button. Only a stopped machine takes it.
        /// </summary>
        /// <param name="stopped">
        /// The stop flip-flop of the CPU.
        /// </param>
        public void Restart(bool stopped) => restart |= stopped;

        /// <summary>
        /// Presses the continue button. Only a stopped machine takes it.
        /// </summary>
        /// <param name="stopped">
        /// The stop flip-flop of the CPU.
        /// </param>
        public void Continue(bool stopped) => continueRun |= stopped;

        /// <summary>
        /// Presses the load button. Only a stopped machine takes it.
        /// </summary>
        /// <param name="stopped">
        /// The stop flip-flop of the CPU.
        /// </param>
        public void Load(bool stopped) => load |= stopped;

        /// <summary>
        /// The 20 ms clock has run out.
        /// </summary>
        public void ClockTick() => clock = true;

        /// <summary>
        /// The clear-clock micro command: drops the clock request and the button requests.
        /// </summary>
        public void ClearClock()
        {
            clock = false;
            ClearButtons();
        }

        /// <summary>
        /// Drops the button requests. A running machine holds them cleared.
        /// </summary>
        public void ClearButtons()
        {
            restart = continueRun = load = false;
        }

        /// <summary>
        /// The micro program has been sent to the master clear routine: the button is up again.
        /// </summary>
        public void MasterClearTaken() => masterClear = false;

        /// <summary>
        /// Gives the most urgent request.
        /// </summary>
        /// <param name="stopped">
        /// The stop flip-flop of the CPU, which is itself the request with the lowest priority.
        /// </param>
        /// <param name="vector">
        /// The number of the request, 0-7.
        /// </param>
        /// <returns>
        /// False when nothing is requested.
        /// </returns>
        public bool TryGetRequest(bool stopped, out PanelVector vector)
        {
            vector = PanelVector.STOP;
            if (masterClear) vector = PanelVector.MACL;
            else if (restart) vector = PanelVector.RSTRT;
            else if (continueRun) vector = PanelVector.CONT;
            else if (load) vector = PanelVector.LOAD;
            else if (clock) vector = PanelVector.MS20;
            else return stopped;
            return true;
        }
    }
}
