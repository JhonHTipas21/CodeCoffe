namespace CodeCoffe.AI.Services;

/// <summary>
/// Service responsible for communicating with Local Ollama or Semantic Kernel
/// to detect "hype" moments based on chat velocity and keywords.
/// </summary>
public class HighlightDetectorService
{
    // private readonly Kernel _kernel;
    
    public HighlightDetectorService()
    {
        // Pseudo-setup for Semantic Kernel
        // var builder = Kernel.CreateBuilder();
        // builder.AddOpenAIChatCompletion("llama3", new Uri("http://localhost:11434"));
        // _kernel = builder.Build();
    }

    public async Task<bool> IsHypeMomentAsync(string chatContext, CancellationToken cancellationToken)
    {
        // Pseudo-logic to invoke semantic kernel
        // var result = await _kernel.InvokePromptAsync("Did this chat context just react to something amazing? Reply true or false. Context: " + chatContext);
        // return bool.Parse(result.GetValue<string>());
        
        return chatContext.Contains("POG", StringComparison.OrdinalIgnoreCase) || 
               chatContext.Contains("WTF", StringComparison.OrdinalIgnoreCase);
    }
}
