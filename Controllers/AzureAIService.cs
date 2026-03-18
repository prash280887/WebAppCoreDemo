using Azure;
using Azure.AI.OpenAI;
using Azure.AI.Projects;
using Azure.Identity;
using OpenAI;
using OpenAI.Assistants;
using OpenAI.Chat;
using System.ClientModel;
using System.Net;
using System.Text;

namespace WebAppCoreDemo.Controllers
{
    public class AzureAIService
    {
        private ChatClient _client;
        private IConfiguration _config;
        private ILogger<AzureAIService> _logger;
        private readonly string _agentId;
        public AzureAIService(ChatClient client, IConfiguration config, ILogger<AzureAIService> logger)
        {
            _logger = logger;
            _config = config;
        }

        public string GetAgentResponseAsync(string userMessage)
        {
            AzureOpenAIClient azureClient = new(new Uri(_config["AzureOpenAI:Endpoint"]), new AzureKeyCredential(_config["AzureOpenAI:Key"]));
            ChatClient _client = azureClient.GetChatClient("gpt-4.1-mini");//DEPLOYEMTNNAME 

            ChatCompletion completion = _client.CompleteChat(
                       [
                     new SystemChatMessage("You are a helpful assistant."),
                     new UserChatMessage(userMessage),
                    // new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),
                     //new UserChatMessage("What's the best way to train a parrot?"),
                 ]);

            StringBuilder sb = new StringBuilder();
            Console.WriteLine($"Model={completion.Model}");
            foreach (ChatMessageContentPart contentPart in completion.Content)
            {
                string message = contentPart.Text;
                Console.WriteLine($"Chat Role: {completion.Role}");
                Console.WriteLine("Message:");
                Console.WriteLine(message);
                sb.AppendLine($"Chat Role: {completion.Role}");
                sb.AppendLine("Message ; " + message);
            }

            return sb.ToString();
        }
    }
}
