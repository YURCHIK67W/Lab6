namespace Lab6.Adapters
{
    public class XmlData
    {
        private readonly string text;

        public XmlData(string text)
        {
            this.text = text;
        }

        public string ReadXml()
        {
            return text;
        }
    }
}
