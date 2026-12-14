using Grpc.Core;
using Greet;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace GreeterGrpcServer;

public class GreeterService(ILogger<GreeterService> logger) : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        logger.LogInformation($"Sending hello to {request.Name.FullName}");

        return Task.FromResult(new HelloReply
        {
            Message = $"Hello {request.Name.FullName}"
        });
    }
}
