using Grpc.Core;
using GrpcMessageServer;

namespace GrpcServer.Services
{
    public class MessageService : Message.MessageBase
    {
        public override async Task<MessageResponse> SendMessage(MessageRequest request, ServerCallContext context)
        {
            await Console.Out.WriteLineAsync($"Message: {request.Message} | {request.Name}");
            return new MessageResponse
            {
                Message = "Mesaj başarıyla alındı."
            };
        }
    }
}
