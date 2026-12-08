using System.IO;
using System.Text;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;

namespace AndroidApp.Services;

public static class FileHelper
{
    public static async Task WriteToFileAsync(IStorageFile file, string data)
    {
        await using var stream = await file.OpenWriteAsync();

        if (stream.CanSeek)
        {
            stream.SetLength(0);
            stream.Position = 0;
        }

        await using var writer = new StreamWriter(stream, new UTF8Encoding(false));
        await writer.WriteAsync(data);
    }

    public static async Task<string> ReadFromFileAsync(IStorageFile file)
    {
        await using var stream = await file.OpenReadAsync();
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return await reader.ReadToEndAsync();
    }
}
