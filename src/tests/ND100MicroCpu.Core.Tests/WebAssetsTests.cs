//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using NUnit.Framework;

namespace ND100MicroCpu.Core.Tests
{
    /// <summary>
    /// The web emulator serves its own copies of the control store images and listings from
    /// wwwroot; they must be byte for byte the files in ND100MicroCpu.Core\microcode, or the browser
    /// runs different micro code than the console and the tests. eng\sync-web-assets.ps1 refreshes them.
    /// </summary>
    [TestFixture]
    public class WebAssetsTests
    {
        static string WebAssets() => Path.Combine(TestPaths.SrcDir(), "ND100MicroCpu.Web", "wwwroot", "Assets");

        [TestCase("ND-100-3033S.CODE", "ND-100-3033S-CODE.TXT")]
        [TestCase("ND-100-3033S.LISTING.TXT", "ND-100-3033S-LISTING.TXT")]
        [TestCase("ND-100-3033S.MAP", "ND-100-3033S-MAP.TXT")]
        [TestCase("ND-100-3033E-CX.CODE", "ND-100-3033E-CX-CODE.TXT")]
        [TestCase("ND-100-3033E-CX.LISTING.TXT", "ND-100-3033E-CX-LISTING.TXT")]
        [TestCase("ND-100-3033E-CX.MAP", "ND-100-3033E-CX-MAP.TXT")]
        [TestCase("ND-110-RASK.CODE", "ND-110-RASK-CODE.TXT")]
        [TestCase("ND-110-RASK.LISTING.TXT", "ND-110-RASK-LISTING.TXT")]
        [TestCase("ND-120-DELILAH-L.CODE", "ND-120-DELILAH-L-CODE.TXT")]
        [TestCase("ND-120-DELILAH-L.LISTING.TXT", "ND-120-DELILAH-L-LISTING.TXT")]
        public void WebAssetMatchesCoreMicrocode(string coreName, string webName)
        {
            string core = Path.Combine(TestPaths.MicrocodeDir(), coreName);
            string web = Path.Combine(WebAssets(), webName);
            Assert.That(File.Exists(core), Is.True, $"missing {core}");
            Assert.That(File.Exists(web), Is.True, $"missing {web} - run eng\\sync-web-assets.ps1");
            byte[] a = File.ReadAllBytes(core);
            byte[] b = File.ReadAllBytes(web);
            Assert.That(b.Length, Is.EqualTo(a.Length), $"{webName} differs in size from {coreName} - run eng\\sync-web-assets.ps1");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    Assert.Fail($"{webName} differs from {coreName} at byte {i} - run eng\\sync-web-assets.ps1");
                }
            }
        }
    }
}
