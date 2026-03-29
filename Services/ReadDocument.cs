using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TeleprompterApp.Services
{
    public static class ReadDocument
    {
        public static string ReadDocxText(string filepath)
        {

            var sb = new StringBuilder();
            using var wordDoc = WordprocessingDocument.Open(filepath, false);
            var body = wordDoc.MainDocumentPart?.Document?.Body;

            if (body == null)
            {
                MessageBox.Show("The body was null, returning");
                return string.Empty;
            }
             

            foreach (var paragraph in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
            {
                string line = paragraph.InnerText?.Trim() ?? string.Empty;
                if(!string.IsNullOrWhiteSpace(line))
                {
                    sb.Append(line);
                    sb.Append("\n\n");
                }
            }
            return sb.ToString();
        }
    }
}
