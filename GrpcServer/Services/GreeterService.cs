using Grpc.Core;

namespace GrpcServer.Services
{
    public class MessageGreeterService : MessageGreeter.MessageGreeterBase
    {
        private readonly ILogger<MessageGreeterService> _logger;
        public MessageGreeterService(ILogger<MessageGreeterService> logger)
        {
            _logger = logger;
        }

        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            Console.WriteLine(request.Name);
            return Task.FromResult(new HelloReply
            {
                Message = "Merhaba" + request.Name + " Sunucudan cevap dönüldü."
            });

        }
    }
}
