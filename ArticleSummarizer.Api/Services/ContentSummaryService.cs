using Microsoft.Extensions.AI;

namespace ArticleSummarizer.Api.Services
{
    public class ContentSummaryService(IChatClient chatClient, IHttpClientFactory httpClientFactory)
    {
        async Task<string> GetContentAsync(string path)
        {
            var httpClient = httpClientFactory.CreateClient("content-source");
            var response = await httpClient.GetAsync(path);

            response.EnsureSuccessStatusCode();

            var htmlContent = await response.Content.ReadAsStringAsync();
            return htmlContent;
        }

        public async Task<string> SummarizeContentAsync(string url)
        {
            string content = await GetContentAsync(url);

            var response = await chatClient.GetResponseAsync($@"""
            Sen bir blog içerik asistanısın.
            Aşağıdaki blog yazısını analiz et:
            {content}
            Mümkün mertebe bu içerikte nelerden bahsediliyor bunu özetle.
            Vereceğin çıktı şu formatta olsun :
            ### ÖZET ### (Max 250 kelime)
            ...
            ### Vurgulanması Gereken Noktalar ###
            ...
            ### Ana Etiketler ###
            ...
            ### Kategori ### (Tahminen hangi kategoriye girdiğini sen söyle)
            ...
            """);

            return response.Messages[0].Text;
        }
    }
}
