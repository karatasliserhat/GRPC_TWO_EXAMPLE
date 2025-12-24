using Grpc.Core;
using GrpcBiDirectionalStreamingMessageServer;

namespace GrpcServer.Services
{
    public class BiDirectionalStreamingMessageService : BiDirectionalStreamingMessage.BiDirectionalStreamingMessageBase
    {
        public override async Task SendMessage(IAsyncStreamReader<MessageRequest> requestStream, IServerStreamWriter<MessageResponse> responseStream, ServerCallContext context)
        {

            var task1 = Task.Run(async () =>
            {
                while (await requestStream.MoveNext(context.CancellationToken))
                {
                    Console.WriteLine($"Message: {requestStream.Current.Message} | Name: {requestStream.Current.Name}");
                }
            });


            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(1000);

                await responseStream.WriteAsync(new MessageResponse
                {
                    Message = $"Mesaj alındı. {i}",
                });
            }

            await task1;
        }
    }
}
