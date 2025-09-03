using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PokemonAutonoma.Models;
using PokemonAutonoma.Services;

namespace PokemonAutonoma.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PokemonService _pokemonService;

        public HomeController(ILogger<HomeController> logger, PokemonService pokemonService)
        {
            _logger = logger;
            _pokemonService = pokemonService;
        }

        public async Task<IActionResult> Index()
        {
            var pokemons = await _pokemonService.GetPokemonAsync();
            return View(pokemons);
        }
        public async Task<IActionResult> Details(int id)
        {
            var pokemon = await _pokemonService.GetPokemonByIdAsync(id);
            return View(pokemon);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
