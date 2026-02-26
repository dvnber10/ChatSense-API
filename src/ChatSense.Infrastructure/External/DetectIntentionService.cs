using System;
using System.Linq;
using ChatSense.Application.Interfaces.External;
using ChatSense.Domain.Enums;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.Extensions.ML; // Necesario para PredictionEnginePool

namespace ChatSense.Infrastructure.External
{
    public class IntentData
    {
        [LoadColumn(0)] public string? Text { get; set; }
        [LoadColumn(1)] public string? Label { get; set; }
    }

    public class Prediction
    {
        [ColumnName("PredictedLabel")]
        public string PredictionIntent { get; set; } = string.Empty;
        public float[] Score { get; set; } = Array.Empty<float>();
    }

    public class DetectIntentionService : IDetectIntentionService
    {
        private readonly PredictionEnginePool<IntentData, Prediction> _predictionEnginePool;

        // Inyectamos el PredictionEnginePool (configurado en Program.cs)
        public DetectIntentionService(PredictionEnginePool<IntentData, Prediction> predictionEnginePool)
        {
            _predictionEnginePool = predictionEnginePool;
        }

        public Intention Detect(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return Intention.Unknow;

            // 1. Realizar la predicción usando el Pool (Thread-safe)
            var input = new IntentData { Text = text };
            var prediction = _predictionEnginePool.Predict(input);

            // 2. Obtener el Score más alto (Confianza)
            float maxScore = prediction.Score.Max();
            string cleanedIntent = prediction.PredictionIntent
            .Replace("\"", "") // Quita las comillas dobles
            .Trim();

            // Log de depuración (puedes usar ILogger aquí)
            Console.WriteLine($"[ML.NET] Texto: {text} | Predicción: {prediction.PredictionIntent} | Confianza: {maxScore:P2}");

            // 3. Umbral de confianza del 70%
            if (maxScore < 0.40f)
            {
                return Intention.Unknow;
            }

            // 4. Mapeo al Enum del Dominio
            if (Enum.TryParse<Intention>(cleanedIntent, true, out var result))
            {
                return result;
            }

            return result;
        }
    }
}