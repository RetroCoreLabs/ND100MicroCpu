//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;

namespace ND100MicroCpu.Core.NDBus
{
    /// <summary>
    /// Floppy drives that diskettes can be put into and taken out of while the machine runs. The images are kept
    /// in memory; what the machine writes stays there until the image is fetched with <see cref="GetImage"/>.
    /// </summary>
    public sealed class FloppyDrives : IFloppyMedia
    {
        private struct Drive
        {
            public byte[]? Image;
            public bool ReadOnly;
            public bool Modified;
        }

        private readonly Drive[] _drives;

        /// <summary>
        /// Creates empty drives.
        /// </summary>
        /// <param name="count">
        /// Number of drives.
        /// </param>
        public FloppyDrives(int count = NdFloppyDma.DriveCount)
        {
            _drives = new Drive[count];
        }

        /// <summary>
        /// Raised with the drive number when a diskette goes in or out.
        /// </summary>
        public event Action<int>? OnDisketteChanged;

        /// <summary>
        /// Number of drives.
        /// </summary>
        public int Count => _drives.Length;

        /// <summary>
        /// Puts a diskette into a drive; one that is there already is taken out.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <param name="image">
        /// The image. A copy is made, so writes do not reach the array of the caller.
        /// </param>
        /// <param name="readOnly">
        /// True for a write-protected diskette.
        /// </param>
        public void Insert(int unit, byte[] image, bool readOnly = false)
        {
            _drives[unit].Image = (byte[])image.Clone();
            _drives[unit].ReadOnly = readOnly;
            _drives[unit].Modified = false;
            OnDisketteChanged?.Invoke(unit);
        }

        /// <summary>
        /// Takes the diskette out of a drive.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        public void Eject(int unit)
        {
            if (_drives[unit].Image == null) return;
            _drives[unit] = default;
            OnDisketteChanged?.Invoke(unit);
        }

        /// <summary>
        /// Turns the write protection of the diskette in a drive on or off.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <param name="readOnly">
        /// True to refuse writes.
        /// </param>
        public void SetReadOnly(int unit, bool readOnly) => _drives[unit].ReadOnly = readOnly;

        /// <summary>
        /// Whether the machine has written on the diskette since it was put in.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// True after a write.
        /// </returns>
        public bool IsModified(int unit) => _drives[unit].Modified;

        /// <summary>
        /// A copy of the diskette as it is now.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// The image, or null for an empty drive.
        /// </returns>
        public byte[]? GetImage(int unit) => (byte[]?)_drives[unit].Image?.Clone();

        /// <summary>
        /// Whether a drive holds a diskette.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// True with a diskette in it; false for a drive that does not exist.
        /// </returns>
        public bool IsAttached(int unit) => unit >= 0 && unit < _drives.Length && _drives[unit].Image != null;

        /// <summary>
        /// Whether the diskette is write-protected.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// True when writes are refused.
        /// </returns>
        public bool IsReadOnly(int unit) => IsAttached(unit) && _drives[unit].ReadOnly;

        /// <summary>
        /// Size of the image.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <returns>
        /// The byte count, 0 for an empty drive.
        /// </returns>
        public long Length(int unit) => IsAttached(unit) ? _drives[unit].Image!.Length : 0;

        /// <summary>
        /// Reads bytes from the diskette.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <param name="position">
        /// Byte offset.
        /// </param>
        /// <param name="byteCount">
        /// Number of bytes.
        /// </param>
        /// <returns>
        /// The bytes, or null when the diskette does not hold all of them.
        /// </returns>
        public byte[]? ReadBlock(int unit, long position, int byteCount)
        {
            if (!IsAttached(unit) || position < 0 || byteCount < 0) return null;
            byte[] image = _drives[unit].Image!;
            if (position + byteCount > image.Length) return null;
            return image.AsSpan((int)position, byteCount).ToArray();
        }

        /// <summary>
        /// Writes bytes on the diskette unless it is write-protected.
        /// </summary>
        /// <param name="unit">
        /// The drive number.
        /// </param>
        /// <param name="position">
        /// Byte offset.
        /// </param>
        /// <param name="data">
        /// The bytes.
        /// </param>
        public void WriteBlock(int unit, long position, byte[] data)
        {
            if (!IsAttached(unit) || _drives[unit].ReadOnly || position < 0) return;
            byte[] image = _drives[unit].Image!;
            if (position + data.Length > image.Length) return;
            data.CopyTo(image, (int)position);
            _drives[unit].Modified = true;
        }

        /// <inheritdoc/>
        public void Format(int unit, byte[] image)
        {
            // The same diskette is still in the drive, so OnDisketteChanged is not raised.
            if (!IsAttached(unit) || _drives[unit].ReadOnly) return;
            _drives[unit].Image = (byte[])image.Clone();
            _drives[unit].Modified = true;
        }
    }
}
