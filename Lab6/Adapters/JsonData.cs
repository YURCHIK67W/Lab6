namespace Lab6.Adapters
{
    public class JsonData
    {
        private readonly string text;

        public JsonData(string text)
        {
            this.text = text;
        }

        public string ReadJson()
        {
            return text;
        }
    }
}
