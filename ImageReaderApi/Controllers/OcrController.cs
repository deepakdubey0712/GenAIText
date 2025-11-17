using ImageReaderApi.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ImageReaderApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OcrController : ControllerBase
    {
        private readonly IImageAnalysisService _imageService;

        public OcrController(IImageAnalysisService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("extract-text")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> ExtractText(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("No image uploaded.");

            try
            {
                using var stream = image.OpenReadStream();
                var extractedText = await _imageService.ExtractTextAsync(stream);

                return Ok(new
                {
                    text = extractedText
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error analyzing image: {ex.Message}");
            }
        }
    }
}
