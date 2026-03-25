using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1;
internal class ContentService
{
    private readonly HttpClient _httpClient = new HttpClient();
    public async Task<string> GetWebsiteContentAsync(string url)
    {
        return await _httpClient.GetStringAsync(url);
    }
}
