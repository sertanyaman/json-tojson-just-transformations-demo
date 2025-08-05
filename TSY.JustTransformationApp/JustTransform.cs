using Google.Protobuf.WellKnownTypes;
using JUST;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Security.Cryptography.Xml;
using System.Xml;
using TSY.JustTransformationApp.Models;

namespace TSY.JustTransformationApp
{
    public class JustTransform
    {
        private readonly ILogger<JustTransform> _logger;

        public JustTransform(ILogger<JustTransform> logger)
        {
            _logger = logger;
        }

        [Function("JustTransform")]
        public static async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
        {
            TransformatorRequestBody reqBody;
            JObject inputJson;
            string transformatorString;

            // Read the string request body
            string stringBody = await new StreamReader(req.Body).ReadToEndAsync();

            // Parse the outer body as a JSON and validate
            try
            {
                reqBody = JsonConvert.DeserializeObject<TransformatorRequestBody>(stringBody);
                inputJson = reqBody.Input;
                transformatorString = JsonConvert.SerializeObject(reqBody.Transformator);
            }
            catch (JsonException ex)
            {
                return new BadRequestObjectResult($"Invalid JSON in request body: {ex.Message}");
            }

            string result = "{}";
            //do transformation
            try
            {
                result = new JsonTransformer().Transform(transformatorString, inputJson);
                //return pretty print string
                result = JValue.Parse(result).ToString(Newtonsoft.Json.Formatting.Indented);
            }
            catch (Exception ex)
            {
                return new BadRequestObjectResult("JSON transformation error: " + ex.Message);
            }

            // Return transformed JSON
            return new OkObjectResult(result);
        }
    }
}
