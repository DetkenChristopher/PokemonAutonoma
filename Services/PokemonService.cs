using PokemonAutonoma.Models;
using Newtonsoft.Json;

namespace PokemonAutonoma.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        
        public async Task<List<Pokemon>> GetPokemonAsync(int limit = 30)
        {
            try
            {
                
                var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon?limit={limit}");
                var listResponse = JsonConvert.DeserializeObject<PokemonListResponse>(response);

                if (listResponse?.results == null)
                    return new List<Pokemon>();

                
                var tasks = listResponse.results.Select(async item =>
                {
                    try
                    {
                        var pokeResponse = await _httpClient.GetStringAsync(item.url);
                        return JsonConvert.DeserializeObject<Pokemon>(pokeResponse);
                    }
                    catch
                    {
                        return null; 
                    }
                });

                var pokemons = await Task.WhenAll(tasks);
                return pokemons.Where(p => p != null).ToList();
            }
            catch
            {
                return new List<Pokemon>(); 
            }
        }

        
        public async Task<Pokemon> GetPokemonByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetStringAsync($"https://pokeapi.co/api/v2/pokemon/{id}");
                var pokemon = JsonConvert.DeserializeObject<Pokemon>(response);
                return pokemon ?? new Pokemon();
            }
            catch
            {
                return new Pokemon(); 
            }
        }
    }

    public class PokemonListResponse
    {
        public List<PokemonListItem> results { get; set; }
    }

    public class PokemonListItem
    {
        public string name { get; set; }
        public string url { get; set; }
    }
}
