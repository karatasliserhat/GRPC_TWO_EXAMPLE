
using Grpc.Net.Client;
using GrpcDownloadClient;

using var channel = GrpcChannel.ForAddress("http://localhost:5243");

var client = new FileDownloadService.FileDownloadServiceClient(channel);

var path = @"D:\2025NetProjects\GRPC_TWO_EXAMPLE\grpcDownloadClient\Download";

var fileDonwloadInfo = new FileInfoDownload
{
    FileName = "koronaToplanti",
    FileExtension = ".mp3",


};

var requestDownload = client.DownloadService(fileDonwloadInfo);
CancellationToken cancellationToken = new();
FileStream fileStream = null;
int count = 0;
decimal chunkSize = 0;
try
{
    while (await requestDownload.ResponseStream.MoveNext(cancellationToken))
    {
        if (count++ == 0)
        {
            fileStream = new FileStream($"{path}\\{requestDownload.ResponseStream.Current.Info.FileName}{requestDownload.ResponseStream.Current.Info.FileExtension}", FileMode.CreateNew);
            fileStream.SetLength(requestDownload.ResponseStream.Current.FileSize);
        }

        var buffer = requestDownload.ResponseStream.Current.Buffer.ToByteArray();
        await fileStream!.WriteAsync(buffer, 0, buffer.Length);
        Console.WriteLine($"{Math.Round(((chunkSize += requestDownload.ResponseStream.Current.ReadedByte) * 100) / requestDownload.ResponseStream.Current.FileSize)}");

    }
}
catch (Exception)
{

    throw;
}

await fileStream!.DisposeAsync();
fileStream.Close();
