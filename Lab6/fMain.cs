using System;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using Lab6.Adapters;
using Newtonsoft.Json;

namespace Lab6
{
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
        }

        private void btnToJson_Click(object sender, EventArgs e)
        {
            Convert(() =>
            {
                IJsonSource adapter = new XmlToJsonAdapter(new XmlData(tboxXml.Text));
                tboxJson.Text = adapter.GetJson().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            }, "XML перетворено в JSON");
        }

        private void btnToXml_Click(object sender, EventArgs e)
        {
            Convert(() =>
            {
                IXmlSource adapter = new JsonToXmlAdapter(new JsonData(tboxJson.Text));
                tboxXml.Text = adapter.GetXml().Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            }, "JSON перетворено в XML");
        }

        private void Convert(Action action, string success)
        {
            try
            {
                action();
                lbStatus.Text = success;
            }
            catch (Exception ex) when (ex is XmlException || ex is JsonException
                || ex is InvalidOperationException || ex is ArgumentException)
            {
                lbStatus.Text = "Помилка перетворення";
                MessageBox.Show("Перевірте вхідні дані: " + ex.Message, "Помилка");
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Filter = "XML та JSON|*.xml;*.json" })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                bool isXml = Path.GetExtension(dialog.FileName).ToLower() == ".xml";
                (isXml ? tboxXml : tboxJson).Text = File.ReadAllText(dialog.FileName);
                (isXml ? tboxJson : tboxXml).Clear();
                lbStatus.Text = "Відкрито: " + Path.GetFileName(dialog.FileName);
            }
        }

        private void btnSaveXml_Click(object sender, EventArgs e)
        {
            SaveText(tboxXml.Text, "XML|*.xml");
        }

        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            SaveText(tboxJson.Text, "JSON|*.json");
        }

        private void SaveText(string text, string filter)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Немає даних для збереження.", "Увага");
                return;
            }

            using (var dialog = new SaveFileDialog { Filter = filter })
            {
                if (dialog.ShowDialog() != DialogResult.OK) return;

                File.WriteAllText(dialog.FileName, text);
                lbStatus.Text = "Збережено: " + Path.GetFileName(dialog.FileName);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tboxXml.Clear();
            tboxJson.Clear();
            lbStatus.Text = "Поля очищено";
        }
    }
}
