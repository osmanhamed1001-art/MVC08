namespace GymManagementG04.Services.Interface
{
    public interface IAttachmentService
    {
        public Task<string?>UpLoadAsync(Stream filestream,string fileName, string folderName, CancellationToken ct = default);
        bool Delete(string fileName, string folderName);
        (Stream Stream ,string contentType)? GetFile(string fileName, string folderName);


    }
}
