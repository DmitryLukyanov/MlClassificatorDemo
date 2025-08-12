using Microsoft.ML;
using Microsoft.ML.Data;

namespace MlClassificator.Services
{
    public record ErrorSample(string Message, string Label);

    public class ErrorPrediction
    {
        public string Message { get; set; } = string.Empty; // Error message input
        [ColumnName("PredictedLabel")]
        public string PredictedLabel { get; set; } = string.Empty; // Predicted error type
        public float[]? Score { get; set; } // Probability scores for each class
    }

    public static class MlService
    {
        public static string PredicLabel(List<ErrorSample> training, ErrorSample target, float score = 0.7f)
        {
            var mlContext = new MLContext(seed: 42);

            // Load dataset
            var fullDataSet = mlContext.Data.LoadFromEnumerable(training);
            // Massage dataset data
            var split = mlContext.Data.TrainTestSplit(
                fullDataSet,
                // 80% - split.TrainSet, 20% - split.TestSet
                testFraction: 0.2,
                // randomization for selection
                seed: 42);

            const string FeaturesField = "Features";
            var pipeline = mlContext.Transforms.Conversion
                // Convert string in ErrorSample.Label from the dataset to numerical keys
                .MapValueToKey(outputColumnName: nameof(ErrorSample.Label), inputColumnName: nameof(ErrorSample.Label))
                // Convert string in ErrorSample.Message numeric feature vectors (Features)
                .Append(
                    estimator: mlContext.Transforms.Text.FeaturizeText(outputColumnName: FeaturesField, inputColumnName: nameof(ErrorSample.Message)))
                // Cache intermediate results to speed up training
                .AppendCacheCheckpoint(mlContext)
                .Append(
                    // Add SdcaMaximumEntropy trainer algorithm
                    // Output: the trained model that can calcualte probabilities for classes
                    estimator: mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy(labelColumnName: nameof(ErrorSample.Label), featureColumnName: FeaturesField))
                .Append(
                    estimator: mlContext.Transforms.Conversion.MapKeyToValue(nameof(ErrorPrediction.PredictedLabel))); // Convert numeric predictions back to strings

            // Actual training the model on the training set
            var model = pipeline.Fit(split.TrainSet);

            // Evaluate the model's accuracy on the test set
            var preds = model.Transform(split.TestSet);
            var metrics = mlContext.MulticlassClassification.Evaluate(preds);
            // Console.WriteLine($"MicroAccuracy: {metrics.MicroAccuracy:0.000}, MacroAccuracy: {metrics.MacroAccuracy:0.000}, LogLoss: {metrics.LogLoss:0.000}");

            // Save the trained model to disk
            //var modelPath = Path.Combine(Environment.CurrentDirectory, "error-classifier.zip");
            //mlContext.Model.Save(model, split.TrainSet.Schema, modelPath);

            // Create a prediction engine for single predictions
            var engine = mlContext.Model.CreatePredictionEngine<ErrorSample, ErrorPrediction>(model);

            var prediction = engine.Predict(target); // Predict error category for message

            // Find the best score and its corresponding label
            float maxScore = prediction!.Score!.Max();
            string bestLabel = prediction.PredictedLabel;

            // Only return label if score >= 0.7 (70% confidence)
            if (maxScore >= score)
            {
                return bestLabel;
            }
            else
            {
                return "Unknown"; // or null
            }
        }
    }
}
