namespace FileAnalyzer.Interfaces
{
    public interface IFileReader
    {
        // Dosya yolunu alacak ve geriye dosyanın içindeki tüm metni döndürecek bir metot sözleşmesi.
        string Read(string filePath);
    }
}