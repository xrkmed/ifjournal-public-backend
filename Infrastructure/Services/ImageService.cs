using System.Text.RegularExpressions;

namespace IFJournal.API.Infrastructure.Services;

public interface IImageService
{
    Task<string?> SaveImageAsync(string? base64String, string folderName);
}

// TODO: Alterar isso aqui futuramente para mandar para o AWS S3.
public class ImageService(IWebHostEnvironment environment) : IImageService
{
    public async Task<string?> SaveImageAsync(string? base64String, string folderName)
    {
        if (string.IsNullOrWhiteSpace(base64String))
            return null;

        var matches = Regex.Match(base64String, @"data:(?<type>.+?);base64,(?<data>.+)");
        if (!matches.Success)
            return null;

        var base64Data = matches.Groups["data"].Value;
        var imageBytes = Convert.FromBase64String(base64Data);
        
        var fileName = $"{Guid.NewGuid()}.jpg";
        var folderPath = Path.Combine(environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), folderName);
        
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);
            
        var filePath = Path.Combine(folderPath, fileName);
        await File.WriteAllBytesAsync(filePath, imageBytes);
        
        return $"/images/{folderName}/{fileName}";
    }
}
