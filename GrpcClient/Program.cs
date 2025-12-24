using Grpc.Core;
using Grpc.Net.Client;
using GrpcBiDirectionalStreamingMessageClient;

using var channel = GrpcChannel.ForAddress("http://localhost:5098");

//var client = new MessageGreeter.MessageGreeterClient(channel);


//HelloReply message = await client.SayHelloAsync(
//    new HelloRequest { Name = "Serhat tan istek geldi" });

//Console.WriteLine(message.Message);


//var messageClient = new Message.MessageClient(channel);

//MessageResponse response = await messageClient.SendMessageAsync(

//    new MessageRequest { Message = "Merhaba", Name = "Serhat Tan" });

// Console.WriteLine(response.Message);


//var streamingClient = new ServerStreamMessage.ServerStreamMessageClient(channel);

//var response = streamingClient.SendMessage(new MessageRequest { Message = "Merhaba", Name = "Serhat Tan" });

////await foreach (var message in response.ResponseStream.ReadAllAsync())
////{
////    Console.WriteLine(message.Message);
////}
//CancellationTokenSource cancellationToken = new();
//while(await response.ResponseStream.MoveNext(cancellationToken.Token))
//{
//    Console.WriteLine(response.ResponseStream.Current.Message);
//}


//var clientStreamingMessage = new ClientStreamingMessage.ClientStreamingMessageClient(channel);



//var requestResponse = clientStreamingMessage.SendMessage();

//for (int i = 0; i < 10; i++)
//{
//    await Task.Delay(1000);
//    await requestResponse.RequestStream.WriteAsync(new MessageRequest
//    {
//        Message = $"Merhaba {i}",
//        Name = "Serhat Tan"
//    });
//}

//await requestResponse.RequestStream.CompleteAsync();

//Console.WriteLine((await requestResponse.ResponseAsync).Message);


var biDirectionalClientMessage = new BiDirectionalStreamingMessage.BiDirectionalStreamingMessageClient(channel);

var requestResponse = biDirectionalClientMessage.SendMessage();

var readTask = Task.Run(async () =>
{
    for (int i = 0; i < 10; i++)
    {
        await Task.Delay(1000);
        await requestResponse.RequestStream.WriteAsync(new MessageRequest
        {
            Message = $"Merhaba {i}",
            Name = "Serhat Tan"
        });
    }
});

await foreach (var response in requestResponse.ResponseStream.ReadAllAsync())
{
    Console.WriteLine(response.Message);
}

await readTask;
await requestResponse.RequestStream.CompleteAsync();