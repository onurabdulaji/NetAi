

using NetCoreAI.Project3_RapidApi.ViewModels;
using Newtonsoft.Json;

List<ApiSeriesViewModel> apiSeriesViewModels = new List<ApiSeriesViewModel>();

var client = new HttpClient();
var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/series/"),
    Headers =
    {
        { "x-rapidapi-key", "74d930784emshac5d94d7a6c6649p1419bfjsn43e7e170036b" },
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
    },
};
using (var response = await client.SendAsync(request))
{
    response.EnsureSuccessStatusCode();
    var body = await response.Content.ReadAsStringAsync();
    apiSeriesViewModels = JsonConvert.DeserializeObject<List<ApiSeriesViewModel>>(body);
    foreach (var series in apiSeriesViewModels)
    {
        Console.WriteLine(series.rank + "-" + series.title + "-FilmPuani: " + series.rating + "-Yapim Yili: " + series.year);
    }
}

Console.ReadLine();