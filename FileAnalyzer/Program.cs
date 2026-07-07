using System;
using System.Windows.Forms;
using FileAnalyzer.Interfaces; 
using FileAnalyzer.Services;  

namespace FileAnalyzer
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to MSE File Analyzer!");
            Console.WriteLine("Please select a file to analyze...");

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text and Word Files (*.txt;*.docx)|*.txt;*.docx|All files (*.*)|*.*";
                openFileDialog.Title = "Select a File to Analyze";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string selectedFilePath = openFileDialog.FileName;
                    Console.WriteLine($"\nFile successfully selected!");
                    Console.WriteLine($"File Path: {selectedFilePath}");

                    // 1. AŞAMA: Dosyayı Okuma
                    Console.WriteLine("\nReading file...");
                    
                    IFileReader reader;
                    // Program.cs içerisindeki okuma kısmı:
                    string extension = System.IO.Path.GetExtension(selectedFilePath).ToLower();

                    if (extension == ".docx")
                    {
                        reader = new DocxFileReader();
                    }
                    else if (extension == ".txt")
                    {
                        reader = new TxtFileReader();
                    }
                    else
                    {
                        // Desteklenmeyen format hatası buraya!
                        string errorMsg = "Error: Unsupported file format. Please select a valid .txt or .docx file.";
                        Console.WriteLine(errorMsg);
                        Logger.Log(errorMsg);
                        return; // Programı devam ettirme
                    }

                    // Uzantıya göre doğru okuyucuyu (işçiyi) seçiyoruz
                    if (extension == ".docx")
                    {
                        reader = new DocxFileReader();
                    }
                    else
                    {
                        reader = new TxtFileReader();
                    }

                    string fileContent = reader.Read(selectedFilePath);

                    Console.WriteLine("\n--- File Content Preview ---");
                    if (fileContent.Length > 200)
                        Console.WriteLine(fileContent.Substring(0, 200) + "...\n[Content truncated]");
                    else
                        Console.WriteLine(fileContent);

                    // 2. AŞAMA: Dosyayı Analiz Etme (YENİ EKLENEN KISIM)
                    ContentAnalyzer analyzer = new ContentAnalyzer();
                    analyzer.Analyze(fileContent);
                }
                else
                {
                    Console.WriteLine("\nFile selection was cancelled by the user.");
                }
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}