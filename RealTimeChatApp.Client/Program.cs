using Microsoft.AspNetCore.SignalR.Client;

Console.WriteLine("SignalR Chat Client Starting...");
Console.WriteLine("Enter your JWT token :");
var token = Console.ReadLine();

Console.WriteLine("Enter your userId");
var userId = Console.ReadLine();
var connection = new HubConnectionBuilder()
    .WithUrl("http://localhost:5011/hubs/chat",options => {
        options.AccessTokenProvider = () => Task.FromResult(token);

        options.HttpMessageHandlerFactory = (message) =>
        {
            if (message is HttpClientHandler clinentHandler)
            {
                clinentHandler.ServerCertificateCustomValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;
            }
            return message;
        };
    }) 
    .WithAutomaticReconnect()
    .Build();

// ReceiveMessage handler
connection.On<string, string, DateTime>("ReceiveMessage", (senderId, message, sentAt) =>
{
    Console.WriteLine($"{sentAt} | {senderId}: {message}");
});

// UserTyping handler
connection.On<string>("UserTyping", (senderId) =>
{
    Console.WriteLine($"{senderId} is typing...");
});

await connection.StartAsync();
Console.WriteLine("Connected to ChatHub!");

// Loop to send messages
while (true)
{
    Console.Write("Enter receiverId: ");
    var receiverId = Console.ReadLine();
    Console.Write("Enter message: ");
    var message = Console.ReadLine();

    await connection.InvokeAsync("SendMessage", receiverId, message);
}
