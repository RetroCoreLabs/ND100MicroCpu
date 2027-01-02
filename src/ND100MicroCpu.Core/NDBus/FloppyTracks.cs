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
    /// Tracks that have another format than the image in the drive. On a diskette every track has its own format; an image
    /// holds nothing but the data of the sectors, all in one format. What a card formats in another way is kept here until
    /// the diskette is taken out, or until all its tracks have the new format and it can be an image again.
    /// </summary>
    internal sealed class FloppyTracks
    {
        private struct Track
        {
            public int Format;
            public byte[]? Data;
        }

        /// <summary>
        /// What <see cref="FormatOf"/> gives for a track that is in the image.
        /// </summary>
        public const int InImage = -1;

        // 154 tracks on a drive with 96 tracks an inch, two sides.
        private const int Places = 154 * 2;

        private readonly Track[]?[] _drives;

        /// <summary>
        /// Creates the store, empty.
        /// </summary>
        /// <param name="drives">
        /// Number of drives.
        /// </param>
        public FloppyTracks(int drives)
        {
            _drives = new Track[]?[drives];
        }

        /// <summary>
        /// The format of a track that is kept here.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        /// <param name="track">
        /// The track.
        /// </param>
        /// <param name="side">
        /// The side, 0 or 1.
        /// </param>
        /// <returns>
        /// The number the card gave with the track, or <see cref="InImage"/>.
        /// </returns>
        public int FormatOf(int drive, int track, int side)
        {
            Track[]? tracks = _drives[drive];
            return tracks == null || tracks[(track * 2) + side].Data == null ? InImage : tracks[(track * 2) + side].Format;
        }

        /// <summary>
        /// The data of a track that is kept here.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        /// <param name="track">
        /// The track.
        /// </param>
        /// <param name="side">
        /// The side, 0 or 1.
        /// </param>
        /// <returns>
        /// All sectors of the track; writing in it changes the track. Empty when the track is in the image.
        /// </returns>
        public Span<byte> DataOf(int drive, int track, int side)
        {
            Track[]? tracks = _drives[drive];
            return tracks == null ? default : tracks[(track * 2) + side].Data;
        }

        /// <summary>
        /// Keeps a track that was formatted.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        /// <param name="track">
        /// The track.
        /// </param>
        /// <param name="side">
        /// The side, 0 or 1.
        /// </param>
        /// <param name="format">
        /// A number for the format, 0 or more.
        /// </param>
        /// <param name="data">
        /// All sectors of the track.
        /// </param>
        public void Put(int drive, int track, int side, int format, byte[] data)
        {
            Track[] tracks = _drives[drive] ??= new Track[Places];
            tracks[(track * 2) + side] = new Track { Format = format, Data = data };
        }

        /// <summary>
        /// Forgets one track: it has the format of the image again.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        /// <param name="track">
        /// The track.
        /// </param>
        /// <param name="side">
        /// The side, 0 or 1.
        /// </param>
        public void Remove(int drive, int track, int side)
        {
            Track[]? tracks = _drives[drive];
            if (tracks != null) tracks[(track * 2) + side] = default;
        }

        /// <summary>
        /// Forgets all tracks of a drive.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        public void Clear(int drive) => _drives[drive] = null;

        /// <summary>
        /// Puts the tracks together to an image when the whole diskette has one format.
        /// </summary>
        /// <param name="drive">
        /// The drive number.
        /// </param>
        /// <param name="format">
        /// The format.
        /// </param>
        /// <param name="tracks">
        /// Number of tracks the format has.
        /// </param>
        /// <param name="sides">
        /// Number of sides the format has.
        /// </param>
        /// <returns>
        /// The image, or null while a track is missing or has another format.
        /// </returns>
        public byte[]? WholeDiskette(int drive, int format, int tracks, int sides)
        {
            if (_drives[drive] == null) return null;
            int size = 0;
            for (int i = 0; i < tracks * sides; i++)
            {
                if (FormatOf(drive, i / sides, i % sides) != format) return null;
                size += DataOf(drive, i / sides, i % sides).Length;
            }

            byte[] image = new byte[size];
            int at = 0;
            for (int i = 0; i < tracks * sides; i++)
            {
                Span<byte> data = DataOf(drive, i / sides, i % sides);
                data.CopyTo(image.AsSpan(at));
                at += data.Length;
            }

            return image;
        }
    }
}
