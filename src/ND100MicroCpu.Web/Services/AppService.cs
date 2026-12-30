//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

using System;
using System.Net;
using System.Net.Http;
using System.Xml.Linq;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ND100MicroCpu.Core;
using ND100MicroCpu.Web.Objects;
using static System.Net.WebRequestMethods;

namespace ND100MicroCpu.Web.Services
{
    /// <summary>
    /// The application service the web host registers; adds nothing to <see cref="IAppService"/> today.
    /// </summary>
    public class AppService : IAppService
    {

        /// <summary>
        /// Constructor 
        /// </summary>
        /// <param name="hostEnvironment"></param>
        public AppService(IWebAssemblyHostEnvironment hostEnvironment)
        {
            _baseAddress = hostEnvironment.BaseAddress;
            Utils.OnLogMsg += Utils_OnLogMsg;
        }

        private void Utils_OnLogMsg(string msg, bool eol)
        {
            LogMsg(msg, eol);
        }
    }
}
