using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TSY.JustTransformationApp.Models
{
    internal class TransformatorRequestBody
    {
        JObject input, transformator;

        public TransformatorRequestBody(JObject input, JObject transformator)
        {
            this.input = input;
            this.transformator = transformator;
        }

        public JObject Input { get => input; set => input = value; }
        public JObject Transformator { get => transformator; set => transformator = value; }
    }
}
