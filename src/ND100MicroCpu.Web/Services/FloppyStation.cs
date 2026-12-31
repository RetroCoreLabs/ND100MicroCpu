//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using ND100MicroCpu.Core.NDBus;

namespace ND100MicroCpu.Web.Services
{
    /// <summary>
    /// The floppy drives of the machine with what is in them, the floppy card on the bus, and the paper tape reader
    /// that takes a single program file.
    /// </summary>
    public sealed class FloppyStation
    {
        /// <summary>
        /// What is written on the label of a diskette.
        /// </summary>
        /// <param name="Name">
        /// Name of the volume or the file.
        /// </param>
        /// <param name="Detail">
        /// Product and version, or an empty text.
        /// </param>
        /// <param name="ArchiveId">
        /// The number of the diskette in the software archive, or null for one of the user.
        /// </param>
        public sealed record Label(string Name, string Detail, string? ArchiveId);

        private readonly Label?[] _labels = new Label?[NdFloppyDma.DriveCount];
        private readonly long[] _lastUsed = new long[NdFloppyDma.DriveCount];
        private NDBus? _bus;
        private INDBusDevice? _card;
        private Action<int>? _disketteChanged;
        private NdBinaryLoadDevice? _tape;

        /// <summary>
        /// Creates empty drives.
        /// </summary>
        public FloppyStation()
        {
            Drives.OnDisketteChanged += TellCard;
        }

        /// <summary>
        /// The drives; the diskettes stay in them when the CPU is changed.
        /// </summary>
        public FloppyDrives Drives { get; } = new FloppyDrives();

        /// <summary>
        /// Name of the program in the paper tape reader, or null.
        /// </summary>
        public string? TapeName { get; private set; }

        /// <summary>
        /// The label of the diskette in a drive.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// The label, or null for an empty drive.
        /// </returns>
        public Label? LabelOf(int unit) => _labels[unit];

        /// <summary>
        /// Whether the card has used the drive a moment ago, for its lamp.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// True for a third of a second after a read or a write.
        /// </returns>
        public bool IsBusy(int unit) => _lastUsed[unit] != 0 && Environment.TickCount64 - _lastUsed[unit] < 350;

        /// <summary>
        /// Puts a new floppy card on the bus of a new CPU.
        /// </summary>
        /// <param name="bus">
        /// The bus.
        /// </param>
        public void PlugInto(NDBus bus)
        {
            _bus = bus;
            PlugInCard(bus);
            if (_tape != null) bus.Attach(_tape);
        }

        /// <summary>
        /// True with the older card in the machine, which reads single density only and starts the old monitor
        /// FLO-MON; false with the DMA card, which reads all diskettes.
        /// </summary>
        public bool UsesOldCard { get; private set; }

        /// <summary>
        /// Takes the floppy card out and puts the other kind in; the two have the same addresses.
        /// </summary>
        /// <param name="old">
        /// True for the older card without DMA.
        /// </param>
        public void ChangeCard(bool old)
        {
            if (old == UsesOldCard) return;
            UsesOldCard = old;
            if (_bus == null) return;
            if (_card != null) _bus.Detach(_card);
            PlugInCard(_bus);
        }

        private void PlugInCard(NDBus bus)
        {
            if (UsesOldCard)
            {
                NdFloppyPio pio = new NdFloppyPio(0, Drives);
                pio.OnDriveUsed += LightLamp;
                _disketteChanged = pio.DisketteChanged;
                _card = pio;
            }
            else
            {
                NdFloppyDma dma = new NdFloppyDma(0, bus.Dma, Drives);
                dma.OnDriveUsed += LightLamp;
                _disketteChanged = dma.DisketteChanged;
                _card = dma;
            }

            bus.Attach(_card);
        }

        private void TellCard(int unit) => _disketteChanged?.Invoke(unit);

        private void LightLamp(int unit) => _lastUsed[unit] = Environment.TickCount64;

        /// <summary>
        /// Puts a diskette in a drive.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <param name="image">
        /// The image.
        /// </param>
        /// <param name="label">
        /// What to show for it.
        /// </param>
        public void Insert(int unit, byte[] image, Label label)
        {
            Drives.Insert(unit, image);
            _labels[unit] = label;
        }

        /// <summary>
        /// Takes the diskette out of a drive.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        public void Eject(int unit)
        {
            Drives.Eject(unit);
            _labels[unit] = null;
        }

        /// <summary>
        /// Puts a program in the paper tape reader (device 400 octal), in place of the one that was there.
        /// </summary>
        /// <param name="program">
        /// The bytes on the tape.
        /// </param>
        /// <param name="name">
        /// Its name.
        /// </param>
        public void LoadTape(byte[] program, string name)
        {
            if (_tape != null) _bus?.Detach(_tape);
            _tape = NdBinaryLoadDevice.PaperTapeReader(program);
            _bus?.Attach(_tape);
            TapeName = name;
        }
    }
}
