namespace PokemonAutonoma.Models
{
    public class Sprites
    {
        public string front_default { get; set; }
        public string back_default { get; set; }
        public string front_shiny { get; set; }
        public string back_shiny { get; set; }
        public string front_female { get; set; }
        public string back_female { get; set; }
        public string front_shiny_female { get; set; }
        public string back_shiny_female { get; set; }
    }

    public class TypeInfo
    {
        public TypeDetail type { get; set; }
    }

    public class TypeDetail
    {
        public string name { get; set; }
    }

    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Weight { get; set; }  
        public int Height { get; set; }  
        public Sprites Sprites { get; set; }
        public List<TypeInfo> Types { get; set; } 
    }
}
