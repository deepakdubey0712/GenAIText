namespace ImageReaderApi.Interfaces
{
    public interface IImageAnalysisService
    {
        Task<string> ExtractTextAsync(Stream imageStream);
    }
}