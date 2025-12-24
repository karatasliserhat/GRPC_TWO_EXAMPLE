using Grpc.Core;
using GrpcClientStreamingMessageServer;

namespace GrpcServer.Services
{
    public class ClientStreamingMessageService : ClientStreamingMessage.ClientStreamingMessageBase
    {
        public override async Task<MessageResponse> SendMessage(IAsyncStreamReader<MessageRequest> requestStream, ServerCallContext context)
        {

            //while (await requestStream.MoveNext(context.CancellationToken))
            //{

            //    Console.WriteLine($"Message: {requestStream.Current.Message} | Name: {requestStream.Current.Name}");
            //}

            await foreach (var request in requestStream.ReadAllAsync())
            {
                Console.WriteLine($"Message: {request.Message} | Name: {request.Name}");
            }

            return new MessageResponse
            {
                Message = "Tüm mesajlar başarıyla alındı."
            };
        }
    }
}
