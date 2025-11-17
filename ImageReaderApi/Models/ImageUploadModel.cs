namespace ImageReaderApi.Models
{
    public class ImageUploadModel
    {
        public IFormFile Image { get; set; } = default!;
    }
}