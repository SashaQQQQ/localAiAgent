using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
namespace localAiAgent
{
    public class Dialogue
    {
  
        public static async Task DialogueSimulation(bool withModels)
        {

            if (!withModels)
            {
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("Select what you want to do: \n 1. Check the expiration date of the certificate \n 2. Exit");
                    Console.ResetColor();
                    int answer = 0;
                    bool isOk = int.TryParse(Console.ReadLine(), out answer);
                    
                    switch (answer)
                         {
                             case 1:
                            Console.WriteLine("Please, enter a path to a certificate");
                            string path = Console.ReadLine();
                            Console.WriteLine("Please, enter a password to a certificate");
                            string password = Console.ReadLine();
                            Console.WriteLine(SystemToolsPlugin.Check_certificate(path, password));
                                 break;
                             case 2:

                                 return;
                         }
                }
            }
            else
            {
                Dictionary<string, string> models = Program.models;
                string currentModel = Program.currentModel;
                string loggsPath = Program.loggsPath;

                var kernel =Program.BuildKernel();
                var chatService = kernel.GetRequiredService<IChatCompletionService>();

                var executionSettings = new OpenAIPromptExecutionSettings
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                };

                var history = new ChatHistory();
                history.AddSystemMessage("""
                              You are an assistant that checks X.509 certificates
                              1. If the user asks to check or monitor certificate expiry, call `check_certificate` first
                              2. If certificate expires in a less than 3 days ask the user if he wants you to send the notification, 
                              if the answer is yes only than call `send_email` method or user wants you to send a notification with other information about the certificate
                              """);

                Console.WriteLine("Agent is ready to work. Type your message (or 'exit' to stop the program, '/model' fast/strong to switch models):");
                Console.WriteLine($"Current model is: { models[currentModel]} which is `{currentModel}`");

                while (true)
                {
                    
                    Console.Write("\nYou: ");
                    var input = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(input) || input.ToLower() == "exit") break;
                    if (input.StartsWith("/model "))
                    {
                        currentModel = input[7..].Trim();
                        kernel = Program.BuildKernel();
                        chatService = kernel.GetRequiredService<IChatCompletionService>();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Switched {models[currentModel]}");
                        Console.ResetColor();

                        File.AppendAllText(loggsPath, "Kernel has been rebuilt, time: " + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
                        File.AppendAllText(loggsPath, "Current model is: " + models[currentModel].ToString() + "\n");
                    }
                    else
                    {
                        File.AppendAllText(loggsPath, "User says: " + input + ", " + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
                        history.AddUserMessage(input);
                        var response = await chatService.GetChatMessageContentAsync(
                            history,
                            executionSettings,
                            kernel

                        );
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine($"\nAgent: {response.Content}");
                        Console.ResetColor();

                        history.AddMessage(response.Role, response.Content ?? string.Empty);
                        File.AppendAllText(loggsPath, "Agent answers: " + response.Content + ",  " + DateTime.Now.ToString("HH") + "h" + DateTime.Now.ToString("mm") + "m" + DateTime.Now.ToString("ss") + "s" + "\n");
                    }

                }
            }

        }
    }
}
