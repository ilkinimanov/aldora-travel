using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.Application.Services;

public class FileService : IFileService
{
    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string folderName)
    {
        var uploadsFolder = Path.Combine("wwwroot", folderName);
        if (!Directory.Exists(uploadsFolder))
            Directory.CreateDirectory(uploadsFolder);

        var fullPath = Path.Combine(uploadsFolder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await fileStream.CopyToAsync(stream);
        }

        return Path.Combine(folderName, fileName);
    }
}
