namespace AldoraTravel.Domain.Interfaces;

public interface IFileService : IService
{
    public Task<string> SaveFileAsync(Stream fileStream, string fileName, string folderName);
}
