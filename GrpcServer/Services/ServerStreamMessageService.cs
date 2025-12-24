using Grpc.Core;
using GrpcServerStreamMessageServer;

namespace GrpcServer.Services
{
    public class ServerStreamMessageService : ServerStreamMessage.ServerStreamMessageBase
    {
        public override async Task SendMessage(MessageRequest request, IServerStreamWriter<MessageResponse> responseStream, ServerCallContext context)
        {
            await Console.Out.WriteLineAsync($"Message:{request.Message} | Name: {request.Name}");

            int i = 1;

            while (i <= 10)
            {
                var response = new MessageResponse
                {
                    Message = $"Message Alındı + {i}"
                };

                await Task.Delay(200);
                await responseStream.WriteAsync(response);
                i++;


            }
        }
    }
}
