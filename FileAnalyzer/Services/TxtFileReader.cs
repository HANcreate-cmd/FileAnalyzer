using System;
using System.IO;
using FileAnalyzer.Interfaces;
using FileAnalyzer.Services;

namespace FileAnalyzer.Services
{
    public class TxtFileReader : IFileReader
    {
        public string Read(string filePath)
        {
            try
            {
                // Dosyanın tüm içeriğini tek seferde metin (string) olarak okur
                return File.ReadAllText(filePath);
            }
            catch (Exception ex)
            {
                // Teknik hata ile kullanıcı dostu mesajı birleştiriyoruz
                string errorMessage = $"Error: Could not access the file. Details: {ex.Message}";
    
                // Konsola yaz
                Console.WriteLine(errorMessage);
    
                // Log dosyasına kaydet
                Logger.Log(errorMessage); 
    
                return string.Empty;
            }
        }
    }
}