namespace AdminLte.Demo.Application.DTOs
{
    public class UploadFileDto
    {
        public IFormFile File { get; set; } = default!;

        public string FileType { get; set; } = "";

        public string Extension =>
            Path.GetExtension(File.FileName)
                .ToLowerInvariant();
    }
}
