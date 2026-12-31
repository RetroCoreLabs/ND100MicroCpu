//
// SPDX-License-Identifier: MIT
// Copyright (c) 1985-2026 Ronny Hansen
// RetroCore Labs — https://github.com/RetroCoreLabs/ND100MicroCpu
// ND100MicroCpu — Running yesterday's micro code on today's machines
//

// See https://aka.ms/new-console-template for more information
using Grpc.Net.Client;
using ND100MicroCpu.Debugger.Contracts;
using ProtoBuf.Grpc.Client;


namespace ND100MicroCpu.Debugger.Client;

internal class Program
{
    private static int Main(string[] args)
    {
        int port = 9000;
        if (args.Length == 2 && args[0] == "--port" && int.TryParse(args[1], out int wanted)) port = wanted;
        else if (args.Length != 0)
        {
            Console.Error.WriteLine("Usage: ndmicrodebug-client [--port <n>]");
            return 1;
        }

        using var channel = GrpcChannel.ForAddress($"http://localhost:{port}");
        var client = channel.CreateGrpcService<IDebuggerService>();

        var reply = client.Step(
            new StepRequest { Steps = 1 }).Result;

        Console.WriteLine($"Ran: {reply.Steps}");
        Console.WriteLine($"P is: {reply.P}");

        if (!Console.IsInputRedirected)
        {
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }

        return 0;
    }
}
