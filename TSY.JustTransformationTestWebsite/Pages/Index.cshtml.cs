using JUST;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System;

namespace TSY.JustTransformationTestWebsite.Pages
{
    public class IndexModel : PageModel
    {
        string origJson, transJson, resultJson;
        bool prettyPrint;

        private readonly ILogger<IndexModel> _logger;

        [BindProperty]
        public string OrigJson { get => origJson; set => origJson = value; }
        [BindProperty]
        public string TransJson { get => transJson; set => transJson = value; }
        [BindProperty]
        public string ResultJson { get => resultJson; set => resultJson = value; }
        [BindProperty]
        public bool PrettyPrint { get => prettyPrint; set => prettyPrint = value; }

        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        private string Transform(string json, string transformer, bool prettyPrint)
        {
            JObject jObject;

            //Validate JSON string before
            try
            {
                jObject = JObject.Parse(json);
            }
            catch (Exception ex)
            {
                return "JSON file is invalid: "+ex.Message;
            }

            string result;
            //do transformation
            try
            {
                result = new JsonTransformer().Transform(transformer, jObject);

                if (prettyPrint)
                {
                    result = JValue.Parse(result).ToString(Formatting.Indented);
                }
            }
            catch (Exception ex)
            {
                return "JSON transformation error: " + ex.Message;
            }

            return result;

        }

        public void OnPost()
        {
            if(!(String.IsNullOrEmpty(origJson) || String.IsNullOrEmpty(transJson)))
            {
                ResultJson = Transform(origJson, transJson,prettyPrint);
            }
            else
            {
                ResultJson = "Required fields are missing";
            }

        }

        
    }
}
