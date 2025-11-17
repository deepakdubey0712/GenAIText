using Azure;
using Azure.AI.Vision.ImageAnalysis;
using ImageReaderApi.Configurations;
using ImageReaderApi.Interfaces;
using Microsoft.Extensions.Options;

public class ImageAnalysisService : IImageAnalysisService
{
    private readonly ImageAnalysisClient _client;

    public ImageAnalysisService(IOptions<AzureVisionSettings> options)
    {
        var settings = options.Value;

        if (string.IsNullOrWhiteSpace(settings.Endpoint))
            throw new ArgumentNullException(nameof(settings.Endpoint), "AzureVision:Endpoint is not configured.");

        if (string.IsNullOrWhiteSpace(settings.Key))
            throw new ArgumentNullException(nameof(settings.Key), "AzureVision:Key is not configured.");

        _client = new ImageAnalysisClient(
            new Uri(settings.Endpoint),
            new AzureKeyCredential(settings.Key)
        );

    }

    public async Task<string> ExtractTextAsync(Stream imageStream)
    {
        var response = await _client.AnalyzeAsync(
            BinaryData.FromStream(imageStream),
            VisualFeatures.Read
        );

        var result = response.Value;

        if (result.Read?.Blocks?.Count > 0)
        {
            return string.Join(" ", result.Read.Blocks
                .SelectMany(block => block.Lines.Select(line => line.Text)));
        }

        return "No text found.";
    }
}