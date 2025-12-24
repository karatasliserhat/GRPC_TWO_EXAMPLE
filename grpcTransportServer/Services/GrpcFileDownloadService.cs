using Google.Protobuf;
using Grpc.Core;
using GrpcDownloadServer;


namespace grpcTransportServer.Services
{
    public class GrpcFileDownloadService : FileDownloadService.FileDownloadServiceBase
    {
        public override async Task DownloadService(FileInfoDownload request, IServerStreamWriter<BytesContentDownload> responseStream, ServerCallContext context)
        {

            var path = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot", "UploadedFiles");

            using FileStream fileStream = new($"{path}/{request.FileName}{request.FileExtension}", FileMode.Open, FileAccess.Read);
            byte[] buffer = new byte[2048];

            BytesContentDownload content = new()
            {
                FileSize = fileStream.Length,
                Info = new FileInfoDownload()
                {
                    FileName = Path.GetFileNameWithoutExtension(fileStream.Name),
                    FileExtension = Path.GetExtension(fileStream.Name)
                },
                ReadedByte = 0

            };

            while ((content.ReadedByte = await fileStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                content.Buffer = ByteString.CopyFrom(buffer);
                await responseStream.WriteAsync(content);
            }

            fileStream.Close();
        }
    }
}
