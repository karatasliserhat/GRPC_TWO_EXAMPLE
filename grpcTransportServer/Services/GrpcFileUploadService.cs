using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using GrpcUploadServer;

namespace grpcTransportServer.Services
{
    public class GrpcFileUploadService : FileUploadService.FileUploadServiceBase
    {
        public override async Task<Empty> UploadFile(IAsyncStreamReader<BytesContent> requestStream, ServerCallContext context)
        {

            var path = Path.Combine(Directory.GetCurrentDirectory(),"wwwroot", "UploadedFiles");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            FileStream fileStream = null;

            try
            {
                int count = 0;
                decimal chunkSize = 0;

                while (await requestStream.MoveNext(context.CancellationToken))
                {
                    if (count++ == 0)
                    {
                        fileStream = new FileStream($"{path}/{requestStream.Current.Info.FileName}{requestStream.Current.Info.FileExtension}", FileMode.CreateNew);
                        fileStream.SetLength(requestStream.Current.FileSize);

                    }

                    var buffer = requestStream.Current.Buffer.ToByteArray();
                    await fileStream!.WriteAsync(buffer, 0, buffer.Length);

                    Console.WriteLine($"{Math.Round(((chunkSize += requestStream.Current.ReadedByte) * 100) / requestStream.Current.FileSize)}");
                }
            }
            catch (Exception)
            {

                throw;
            }

            await fileStream!.DisposeAsync();
            fileStream.Close();
            return new Empty();



        }
    }
}
