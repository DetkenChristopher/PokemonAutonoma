namespace PokemonAutonoma.Models
{
    public class PokemonListResponse
    {
        public int count { get; set; }
        public string next { get; set; }
        public string previous { get; set; }
        public List<PokemonListItem> results { get; set; }
    }

    public class PokemonListItem
    {
        public string name { get; set; }
        public string url { get; set; }
    }

}
