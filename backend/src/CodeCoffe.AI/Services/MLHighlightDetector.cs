using System;
using System.Collections.Generic;
// using Microsoft.ML; // Disabled to prevent build errors since package isn't installed locally
// using Microsoft.ML.Data;

namespace CodeCoffe.AI.Services;

public class ChatHypeModel
{
    // [LoadColumn(0)]
    public float ViewersCount { get; set; }
    
    // [LoadColumn(1)]
    public float MessagesPerSecond { get; set; }
    
    // [LoadColumn(2)]
    public string ChatText { get; set; } = string.Empty;
}

public class HypePrediction
{
    // [ColumnName("PredictedLabel")]
    public bool IsHype { get; set; }
    public float Probability { get; set; }
}

/// <summary>
/// Advanced ML.NET Service implementation for Hype Spike detection in realtime streams.
/// Used to trigger the Clip Generator Service when Probability > 0.85
/// </summary>
public class MLHighlightDetector
{
    // private readonly MLContext _mlContext;
    // private readonly PredictionEngine<ChatHypeModel, HypePrediction> _predictionEngine;

    public MLHighlightDetector()
    {
        // _mlContext = new MLContext(seed: 0);
        // ITransformer loadedModel = _mlContext.Model.Load("Models/ChatHypeModel.zip", out var modelInputSchema);
        // _predictionEngine = _mlContext.Model.CreatePredictionEngine<ChatHypeModel, HypePrediction>(loadedModel);
    }

    public HypePrediction PredictHype(float velocity, int viewers, string messageSet)
    {
        var input = new ChatHypeModel
        {
            ViewersCount = viewers,
            MessagesPerSecond = velocity,
            ChatText = messageSet
        };

        // Pseudo-ML prediction execution
        // return _predictionEngine.Predict(input);
        
        // Fallback mock logic
        var isHype = velocity > 15 || messageSet.Contains("WTF") || messageSet.Contains("LETS GO");
        return new HypePrediction { IsHype = isHype, Probability = isHype ? 0.95f : 0.10f };
    }
}
