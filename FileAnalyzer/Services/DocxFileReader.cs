using System;
using System.Text;
using DocumentFormat.OpenXml.Packaging;
using FileAnalyzer.Interfaces;
using FileAnalyzer.Services;

namespace FileAnalyzer.Services
{
    public class DocxFileReader : IFileReader
    {
        public string Read(string filePath)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                
                // Word belgesini salt okunur (false) olarak açıyoruz
                using (WordprocessingDocument wordDoc = WordprocessingDocument.Open(filePath, false))
                {
                    // Belgenin ana gövdesine ulaşıyoruz
                    var body = wordDoc.MainDocumentPart.Document.Body;
                    
                    // İçindeki her bir paragrafı sırayla okuyup metnimize ekliyoruz
                    foreach (var paragraph in body.Elements<DocumentFormat.OpenXml.Wordprocessing.Paragraph>())
                    {
                        sb.AppendLine(paragraph.InnerText);
                    }
                }
                
                return sb.ToString();
            }
            catch (Exception ex)
            {
                // Word dosyaları için daha spesifik bir mesaj olabilir
                string errorMessage = $"Error: The file content could not be processed. It might be corrupted. Details: {ex.Message}";
    
                Console.WriteLine(errorMessage);
                Logger.Log(errorMessage);
    
                return string.Empty;
            }
        }
    }
}