using Azure.Messaging.EventHubs;
using Azure.Messaging.EventHubs.Processor;
using Azure.Storage.Blobs;
using System.Text;
namespace Common
{
    public class EventHubConsumer
    {
        string _eventHubConnectionstring;
        string _eventHubName;
        string _consumerGroup;
        string _storageConnectionstring;
        string _storageContainerName;


        public EventHubConsumer(string EventHubConnectionstring,
                                string EventHubName,
                                string ConsumerGroup,
                                string StorageConnectionstring,
                                string StorageContainerName)
        {
            _eventHubConnectionstring= EventHubConnectionstring;
            _eventHubName= EventHubName;
            _consumerGroup= ConsumerGroup;
            _storageConnectionstring= StorageConnectionstring;
            _storageContainerName= StorageContainerName;
        }
        public async Task ReceiveMessages()
        {
            // Code to receive messages from Event Hub will go here
            
            var blobContainerClient= new BlobContainerClient(_storageConnectionstring, _storageContainerName);
            await blobContainerClient.CreateIfNotExistsAsync();

            var processor = new EventProcessorClient(blobContainerClient, _consumerGroup, _eventHubConnectionstring, _eventHubName);

            // Register handlers for processing events and handling errors
            processor.ProcessEventAsync += ProcessEventHandler;
            processor.ProcessErrorAsync += ProcessErrorHandler;

            // Start the processing
            await processor.StartProcessingAsync();

            Console.WriteLine("Event processor started. Press any key to stop...");
            Console.ReadKey();

            // Stop the processing
            await processor.StopProcessingAsync();
        }

        async Task ProcessEventHandler(ProcessEventArgs eventArgs)
        {
            // Process the event data
            try
            {
                string eventBody = Encoding.UTF8.GetString(eventArgs.Data.Body.ToArray());
                Console.WriteLine($"Event received: {eventBody}");
                
                // Update checkpoint in the blob storage so that the app receives only new events the next time it's run
                await eventArgs.UpdateCheckpointAsync(eventArgs.CancellationToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing event: {ex.Message}");
            }
        }

        Task ProcessErrorHandler(ProcessErrorEventArgs eventArgs)
        {
            // Handle errors
            Console.WriteLine($"Error in partition {eventArgs.PartitionId}: {eventArgs.Exception.Message}");
            return Task.CompletedTask;
        }
    }
}
