using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace Bachend.Services;

public interface IImageService
{
    Task<string?> SaveBase64ImageAsync(string? base64, string folderName);
}

public class ImageService : IImageService
{
    private readonly IWebHostEnvironment _env;

    public ImageService(IWebHostEnvironment env)
    {
        _env = env;
    }

    public async Task<string?> SaveBase64ImageAsync(string? base64, string folderName)
    {
        if (string.IsNullOrWhiteSpace(base64)) return null;
        var parts = base64.Split(",");
        var data = parts.Length == 2 ? parts[1] : parts[0];
        var bytes = Convert.FromBase64String(data);
        var uploads = Path.Combine(_env.WebRootPath ?? Path.Combine(AppContext.BaseDirectory, "wwwroot"), folderName);
        Directory.CreateDirectory(uploads);
        var fileName = $"{Guid.NewGuid():N}.png";
        var path = Path.Combine(uploads, fileName);
        await File.WriteAllBytesAsync(path, bytes);
        var relative = $"/{folderName}/{fileName}".Replace("\\", "/");
        return relative;
    }
}


