using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR.Client;

class Program
{
    static async Task Main()
    {
        const string API_BASE = "http://localhost:8481";    
        const string HUB_PATH = "/hubs/notifications";      
        string jwt = Environment.GetEnvironmentVariable("JWT_TOKEN")
                     ?? "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJqdGkiOiIwMTk5OWU3Ni1kNmUwLTdhNjMtODRiMC1hM2I5MzVhOTMzNzAiLCJuYW1laWQiOiI1NTBlODQwMC1lMjliLTQxZDQtYTcxNi00NDY2NTU0NDAwMDAiLCJ1bmlxdWVfbmFtZSI6ImN1c3RvbWVyIiwicm9sZSI6IkN1c3RvbWVyIiwibmJmIjoxNzU5MzAwMjEyLCJleHAiOjE3NTkzMjkwMTIsImlhdCI6MTc1OTMwMDIxMiwiaXNzIjoiaHR0cDovL2xvY2FsaG9zdDo4MDgwIiwiYXVkIjoiaHR0cDovL2xvY2FsaG9zdDo4MDgwIn0.mlyyF3-N1O04puKod87NXE-z87gmQt95IBEh9uitjAI";            

        var hubUrl = $"{API_BASE}{HUB_PATH}";


        var connection = new HubConnectionBuilder()
            .WithUrl(hubUrl, options => {
                options.AccessTokenProvider = () => Task.FromResult(jwt)!;
            })
            .WithAutomaticReconnect()
            .Build();

        connection.On<object>("notification:new", payload => {
            Console.WriteLine("[RECEIVED] " + payload);
        });

        Console.WriteLine("Connecting to " + hubUrl);
        await connection.StartAsync();
        Console.WriteLine("Connected. Waiting for notifications... (Ctrl+C to exit)");

        await Task.Delay(-1);
    }
}
