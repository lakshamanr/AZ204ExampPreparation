// Default URL for triggering event grid function in the local environment.
// http://localhost:7071/runtime/webhooks/EventGrid?functionName={functionname}
using System;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.EventGrid;
using Microsoft.Extensions.Logging;
using Azure.Messaging.EventGrid;
using Newtonsoft.Json;

namespace AzureEventGridTrigger
{
    public static class AzuresEventGridTrigger
    {
        [FunctionName("AzuresEventGridTrigger")]
        public static void Run(EventGridEvent eventGridEvent, ILogger log)
        {
            try
            {
                //This is the event Grid trigger function 
                dynamic json = JsonConvert.DeserializeObject(eventGridEvent.Data.ToString());
                log.LogInformation($"---------------------------------------------------------------------");
                log.LogInformation($"Event Grid trigger function executed at: {DateTime.Now}");
                log.LogInformation($"Event Grid Event Id: {eventGridEvent.Id}");
                log.LogInformation($"Event Grid Event Type: {eventGridEvent.EventType}");
                log.LogInformation($"Event Grid Event Subject: {eventGridEvent.Subject}");
                log.LogInformation($"Event Grid Event Data: ");
                log.LogInformation($"Event Grid Event URL :{json.url}");
                log.LogInformation(eventGridEvent.Data.ToString());
                log.LogInformation($"---------------------------------------------------------------------");

            }
            catch (Exception ex)
            {
                log.LogError($"Error processing Event Grid event: {ex.Message}");
            }
        }
    }
}
