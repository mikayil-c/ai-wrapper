using Google.GenAI;
using Google.GenAI.Types;

namespace AIWrapper
{
    internal class ApiService
    {
        public static async Task<string> GetResponse(string prompt, string[]? filePaths = null)
        {
            var apiKey = "API_KEY";
            var client = new Client(apiKey: apiKey);
            // Modele farklı biçimlerde içerik yollayacağımız için Part nesnesi tutan bir liste oluşturuyoruz.
            var parts = new List<Part>();

            // Eğer dosyalar seçilmişse ve dizi boş değilse:
            if (filePaths != null && filePaths.Length > 0)
            {
                foreach (var path in filePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        // Dosyanın içeriğini byte listesi haline çeviriyoruz.
                        byte[] fileBytes = await System.IO.File.ReadAllBytesAsync(path);
                        string extension = Path.GetExtension(path).ToLower();

                        // AI modeli için uzantıları anlayabileceği stringlere çeviriyoruz.
                        string mimeType = extension switch
                        {
                            ".jpg" or ".jpeg" => "image/jpeg",
                            ".png" => "image/png",
                            ".webp" => "image/webp",
                            ".pdf" => "application/pdf",
                            ".txt" => "text/plain",
                            _ => "application/octet-stream"
                        };

                        // Parts listesine dosyayı ekliyoruz.
                        parts.Add(new Part
                        {
                            InlineData = new Blob { Data = fileBytes, MimeType = mimeType }
                        });
                    }
                }
            }

            // Metni en son ekliyoruz
            parts.Add(new Part { Text = prompt });

            // Kullandığımız kütüphanenin kuralları gereği bazı işlemler yapıyoruz.
            // (Google.GenAI Nuget sitesinden dokümantasyonu inceleyebilirsiniz.)
            var contents = new List<Content> { new Content { Role = "user", Parts = parts } };

            var response = await client.Models.GenerateContentAsync(
                model: "gemini-3-flash-preview",
                contents: contents
            );

            return response.Text;
        }
    }
}
