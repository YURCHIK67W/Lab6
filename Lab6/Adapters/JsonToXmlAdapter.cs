using System.Linq;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Lab6.Adapters
{
    public class JsonToXmlAdapter : IXmlSource
    {
        private readonly JsonData source;

        public JsonToXmlAdapter(JsonData source)
        {
            this.source = source;
        }

        public string GetXml()
        {
            JToken json = JToken.Parse(source.ReadJson());

            // XML повинен мати один кореневий елемент
            if (json is JArray)
            {
                json = new JObject(new JProperty("item", json));
            }

            var obj = json as JObject;
            if (obj == null)
            {
                throw new JsonSerializationException("JSON має бути об'єктом або масивом.");
            }

            bool hasRoot = obj.Count == 1 && !(obj.Properties().First().Value is JArray);
            XNode document = JsonConvert.DeserializeXNode(obj.ToString(), hasRoot ? null : "root");
            return document.ToString();
        }
    }
}
