//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using ND100MicroCpu.Core;
using ND100MicroCpu.Machine;


// --nd100, --nd100cx, --nd110 (default) or --nd120 picks the CPU.
// --floppy <file> starts a floppy image instead of the test program that comes along; --pio uses the older floppy card.
Enums.CPUType cpuType = Enums.CPUType.ND110;
string? floppy = null;
bool oldFloppyCard = false;
for (int i = 0; i < args.Length; i++)
{
    if (CPU.TryGetTypeFromArgument(args[i], out Enums.CPUType wanted)) cpuType = wanted;
    else if (args[i] == "--floppy" && i + 1 < args.Length) floppy = args[++i];
    else if (args[i] == "--pio") oldFloppyCard = true;
}

TheMachine machine = new TheMachine(cpuType);

if (!machine.Initialize(floppy, oldFloppyCard)) return;
//machine.InitializeRandomData();

Console.TreatControlCAsInput = true; // dont let ctrl-c kill the app, send it to server instead

//Utils.DisableLog = false;

machine.RunFromConsole();
