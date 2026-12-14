using System;
using Common;
using Greet;
using Grpc.Net.Client;
using ConsoleAppFramework;
using System.Threading.Tasks;

namespace GreeterGrcpClient;

internal class Program
{
    static void Main(string[] args)
    {
        ConsoleApp.Run(args, (string name, string serverAddress = "https://localhost:5001") => StartGrpc(name, serverAddress));
    }

    static int StartGrpc(string name, string address)
    {
        using GrpcChannel channel = GrpcChannel.ForAddress(address);
        var client = new Greeter.GreeterClient(channel);

        try
        {
            Name nameToSend = Name.Parse(name);
            Console.WriteLine($"Requesting greeting for: {nameToSend.FullName}");
            var reply =  client.SayHello(new HelloRequest { Name = nameToSend });
            Console.WriteLine($"Response: {reply.Message}");

        } catch(ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return 1;
        }

        return 0;
    }


}
