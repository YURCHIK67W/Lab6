using System.Xml.Linq;
using Newtonsoft.Json;

namespace Lab6.Adapters
{
    public class XmlToJsonAdapter : IJsonSource
    {
        private readonly XmlData source;

        public XmlToJsonAdapter(XmlData source)
        {
            this.source = source;
        }

        public string GetJson()
        {
            XDocument document = XDocument.Parse(source.ReadXml());
            document.Declaration = null;
            return JsonConvert.SerializeXNode(document, Formatting.Indented);
        }
    }
}
