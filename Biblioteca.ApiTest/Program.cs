namespace Biblioteca.ApiTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var httpClient = new HttpClient();

            // Usa la URL HTTPS de tu launchSettings.json
            httpClient.BaseAddress = new Uri("https://localhost:7258/");

            var response = httpClient.GetAsync("api/Autores").Result;
            var json = response.Content.ReadAsStringAsync().Result;

            var autores = Newtonsoft.Json.JsonConvert
                .DeserializeObject<Biblioteca.Modelos.ApiResult<List<Biblioteca.Modelos.Autor>>>(json);

            Console.WriteLine(json);
            Console.ReadLine();
        }
    }
}