namespace ConsoleApp1;
internal class Program
{
    static async Task Main(string[] args)
    {
        //2
        var contentService = new ContentService();

        try
        {
            string html = await contentService.GetWebsiteContentAsync("https://example.com");
            Console.WriteLine(html.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to retrieve website content.");
            Console.WriteLine(ex.Message);
        }

        //3
        // - File.ReadAllTextAsync(...)           = I/O‑bound
        // - HttpClient.GetStringAsync(...)       = I/O‑bound
        // - summing 1 to 50 million in a loop    = I/O‑bound
        // - a database query                     = CPU‑bound


        //4
        var http = new HttpClient();

        Console.WriteLine("A) Starting download...");
        Task<string> downloadTask = http.GetStringAsync("https://example.com");

        Console.WriteLine("B) Doing something else...");

        string content = await downloadTask;
        Console.WriteLine("C) Done! " + content.Length);

        Console.ReadKey();
    }
    //1
    public async Task<string> LoadConfigAsync(string path)
    {
        return await File.ReadAllTextAsync(path);
    }
}
