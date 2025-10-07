using System.IO;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace PaymentNotificationsFunction
{
    public class PaymentNotificationFunction
    {
        private readonly ILogger<PaymentNotificationFunction> _logger;

        public PaymentNotificationFunction(ILogger<PaymentNotificationFunction> logger)
        {
            _logger = logger;
        }

        [Function("PaymentNotification")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = null)] HttpRequestData req,
            FunctionContext context)
        {
            var body = await new StreamReader(req.Body).ReadToEndAsync();
            _logger.LogInformation("Payment notification received: {body}", body);

            var response = req.CreateResponse(System.Net.HttpStatusCode.OK);
            await response.WriteStringAsync(JsonSerializer.Serialize(new { message = "Notification received" }));

            return response;
        }
    }
}
