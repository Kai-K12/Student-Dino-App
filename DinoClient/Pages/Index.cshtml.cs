using Microsoft.AspNetCore.Mvc.RazorPages;
using DinoClient.Models; // Lets us use our DinoInfo class

namespace DinoClient.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        
        // This list will hold the dinos we get from the API.
        // The HTML page will look at this list to draw the table.
        public List<DinoInfo> Dinos { get; set; } = new List<DinoInfo>();

       
        // Injecting the HttpClientFactory so we can make web requests.
        public IndexModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

       
        // OnGetAsync runs automatically when the page loads.
        public async Task OnGetAsync()
        {
            // 1. Create the client we configured in Program.cs
            var client = _httpClientFactory.CreateClient("DinoAPI");

            try
            {
                // 2. Try to get the data from the /api/dino route
                // It automatically converts the JSON into our List<DinoInfo>! Boom!
                var result = await client.GetFromJsonAsync<List<DinoInfo>>("/api/dino");
                
                if (result != null)
                {
                    Dinos = result;
                }
            }
            catch (Exception ex)
            {
                // If the API is offline or crashes, it won't break our whole website.
                // The list will just be empty.
                Console.WriteLine($"Oops, couldn't reach the API: {ex.Message}");
            }
        }
    }
}