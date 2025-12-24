using Google.Protobuf;
using Grpc.Net.Client;
using GrpcUploadClient;

using var channel = GrpcChannel.ForAddress("http://localhost:5243");

var client = new FileUploadService.FileUploadServiceClient(channel);

var path = @"C:\Users\glb90090219\Downloads\indirme\koronaToplanti.mp3";

FileStream fileStream = new(path, FileMode.Open);

byte[] buffer = new byte[2048];

BytesContent content = new()
{
    FileSize = fileStream.Length,
    Info = new GrpcUploadClient.FileInfo()
    {
        FileName = Path.GetFileNameWithoutExtension(fileStream.Name),
        FileExtension = Path.GetExtension(fileStream.Name)
    },
    ReadedByte = 0
};

var response = client.UploadFile();

while ((content.ReadedByte = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
{
    content.Buffer = ByteString.CopyFrom(buffer);

    await response.RequestStream.WriteAsync(content);

}

await response.RequestStream.CompleteAsync();

await fileStream.DisposeAsync();

fileStream.Close();