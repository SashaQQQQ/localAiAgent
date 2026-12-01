using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.IO;
using System.Net.Http.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Serialization;


namespace localAiAgent {
    public class Program
    {
        public static string loggsPath = "loggs" + "_" + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + ".txt";
        public static string currentModel = "";
        public static Dictionary<string, string> models = new Dictionary<string, string>();

        public static async Task Main(string[] args)
        {
            File.WriteAllText(loggsPath, "Session started " + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
            models.Add("strong", "qwen3.8:27b");
            models.Add("fast", "qwen2.5:7b");

            foreach (var model in models)
            {
                bool isAvailable = await IsModelAvailableAsync(model.Value);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine($"Model {model.Value}'s status is: " + (isAvailable ? "available" : "unavailable"));
                Console.ResetColor();
                File.AppendAllText(loggsPath, $"Model {model.Value} is: " + (isAvailable ? "available" : "unavailable") + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
                if(!isAvailable)
                {
                    models.Remove(model.Key);
                    File.AppendAllText(loggsPath, $"Model {model.Value} has been removed from the list" + ", " + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
                }
            }
        
            if (models.Count > 0)
            {
                currentModel = models.Keys.First();
                string availableModels = "";
                foreach (var model in models) { 
                    availableModels += model.Value.ToString() + $" which is {model.Key}; ";                   
                }
                Console.WriteLine($"Available models: {availableModels}");
                Console.WriteLine($"Current model: {currentModel} {models[currentModel]}");
                File.AppendAllText(loggsPath, "Current model is: " + models[currentModel].ToString() + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
               await Dialogue.DialogueSimulation(true);
            }

            if (models.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Unfortunatly, all models are disabled, make sure you activated Ollama.");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("You entered manual mode");
                Console.ResetColor();
              await  Dialogue.DialogueSimulation(false);
            }

        }
          
       
        public static Kernel BuildKernel()
        {
            Console.WriteLine($"Buiding Kernel with {currentModel}");
            var builder = Kernel.CreateBuilder();
            builder.AddOpenAIChatCompletion(
                modelId: models[currentModel],
                apiKey: "not-needed",
                endpoint: new Uri("http://localhost:11434/v1")
            );

            builder.Plugins.AddFromType<SystemToolsPlugin>();
            File.AppendAllText(loggsPath, $"Kernel has been built, current model: {models[currentModel]} {currentModel}, time: " + DateTime.Now.ToString("HH-mm-ss") + "\n");
            return builder.Build();
        }

     /*   public static X509Certificate2 getCertificate()
        {
            try
            {
                return X509CertificateLoader.LoadPkcs12FromFile(
                "C:\\Certs/expires_in_2d.pfx",  // "C:\\Certs/expired.pfx testpass123" "C:\\Certs/my_cert.pfx" "C:\\Certs/expires_in_2d.pfx  testpass123"
                "testpass123",
                X509KeyStorageFlags.Exportable);
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error during getting the certificate: {e.Message}");
                Console.ResetColor();
                return null;
            }

        }
     */
        public static async Task<bool> IsModelAvailableAsync(string modelId, string baseUrl = "http://localhost:11434/v1")
        {
            var http = new HttpClient { Timeout = TimeSpan.FromSeconds(3) };
            try
            {
                var doc = await http.GetFromJsonAsync<JsonDocument>($"{baseUrl.TrimEnd('/')}/models");
                if (doc is null) return false;

                var models = doc.RootElement.GetProperty("data").EnumerateArray();

                return models.Select(m => m.GetProperty("id").GetString())
                             .Any(id => string.Equals(id, modelId));
            }
            catch
            {
                return false;
            }
        }
    }

}


