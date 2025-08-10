// First add the package - dotnet add package Azure.Storage.Queues
using System.Data.Common;
using System.Text.Json;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using storagequeue;

string queueName="appqueue";
string connectionString="DefaultEndpointsProtocol=https;AccountName=storageaccountname;AccountKey=storageaccountkey;EndpointSuffix=core.windows.net";

List<Order> orders=new List<Order>();
orders.Add(new Order {Id=1,CourseName="AZ-204 Developer",Price=10.99m});
orders.Add(new Order {Id=2,CourseName="AZ-104 Azure Administrator",Price=11.99m});
orders.Add(new Order {Id=3,CourseName="Programming in C#",Price=12.99m});

foreach (Order order in orders)
await AddMessage(JsonSerializer.Serialize(order));


async Task AddMessage(string message)
{
    QueueClient queueClient=new QueueClient(connectionString,queueName);
    await queueClient.SendMessageAsync(message);
    Console.WriteLine($"Message added to queue - {message}");
}

async Task PeekMessage(int messageCount)
{
    QueueClient queueClient=new QueueClient(connectionString,queueName);
    PeekedMessage[] messages=await queueClient.PeekMessagesAsync(maxMessages: messageCount);

    foreach(PeekedMessage message in messages)
    {
    Console.WriteLine($"Message ID #{message.MessageId}");
    Console.WriteLine($"Message Body #{message.Body}");
    }

}

async Task ReceiveMessage(int messageCount)
{
    QueueClient queueClient=new QueueClient(connectionString,queueName);
    QueueMessage[] messages=await queueClient.ReceiveMessagesAsync(maxMessages: messageCount);
    // Receiving the messages will make the messages invisible 
    // During this time you can process the messages
    // To delete the message , we need to delete them specifically

// This value is required to delete the Message. If deletion fails using this popreceipt then the message has been dequeued by another client.
    foreach(QueueMessage message in messages)
    {
    Console.WriteLine($"Deleting message with Message ID #{message.MessageId}");
   await queueClient.DeleteMessageAsync(message.MessageId,message.PopReceipt);
    }

}
 int GetQueueLength()
{
    QueueClient queueClient=new QueueClient(connectionString,queueName);
    return  queueClient.GetProperties().Value.ApproximateMessagesCount;
}