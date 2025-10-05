// Program.cs
using System;
using System.Threading.Tasks;
using OpenTelemetry;
using OpenTelemetry.Trace;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI;

namespace AgentTelemetryDemo
{
    internal class Program
    {
        private static async Task Main()
        {
            // 1) OpenTelemetry tracer provider (console exporter)
            using var tracerProvider = Sdk.CreateTracerProviderBuilder()
                .AddSource("agent-telemetry-source")
                .AddConsoleExporter()
                .Build();

            // 2) Create agent and enable OpenTelemetry instrumentation
            AIAgent agent = new AzureOpenAIClient(
                    new Uri("https://myaiserviceluiscoco.openai.azure.com"),
                    new AzureCliCredential())
                .GetChatClient("gpt-4o-mini")
                .CreateAIAgent(instructions: "You are good at telling jokes.", name: "Joker")
                .AsBuilder()
                .UseOpenTelemetry(sourceName: "agent-telemetry-source")
                .Build();

            // 3) Run the agent and print the text response
            Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate."));
        }
    }
}
