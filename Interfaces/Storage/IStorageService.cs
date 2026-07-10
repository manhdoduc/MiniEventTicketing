namespace MiniEventTicketing.Interfaces.Storage;

public interface IStorageServices
{
    // Trả về URL tương đối của ảnh (ví dụ: /media/user123/1680000_abc.jpg)
    Task<string> UploadImageAsync(IFormFile formFile, string fileName, string folderType, int maxWidth = 1080, int maxHeight = 1350);

    Task<bool> DeleteFile(string fileUrl);
}