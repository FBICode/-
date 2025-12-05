using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Асинхронность.Models;

namespace Асинхронность.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        //Симуляция синхронности при помоши task.delay  
        //А так же реализация простоейших реалиционных баз данных с помошью json (:
        private const string USERS_FILE_PATH = "Data/users.json";
        private const string LOCATIONS_FILE_PATH = "Data/location.json";
        private const string GAMES_FILE_PATH = "Data/games.json";

        [HttpGet]
        public ActionResult GetUserInfo()
        {
            var userId = GetFirstUserId();

            var location = GetUserLocation(userId);
            var game = GetUserGame(userId);

            return Ok(new { userId, location, game });
        }
        // тут нам полюбому надо дождаться ибо id нужен (:
        private int GetFirstUserId()
        {
            var usersJson = System.IO.File.ReadAllText(USERS_FILE_PATH);
            var usersData = System.Text.Json.JsonSerializer.Deserialize<UserData>(usersJson);
            int userId = usersData.Users.First().UserID;

            return userId;
        }
        
        //Вот тут и главная фишка мы могли бы тут , не блокируя поток сделать две асинхронные операции
        private string GetUserLocation(int userId)
        {
            var locationsJson = System.IO.File.ReadAllText(LOCATIONS_FILE_PATH);
            var locationsData = System.Text.Json.JsonSerializer.Deserialize<LocationData>(locationsJson)
                ?? throw new NullReferenceException();
            Task.Delay(2000).Wait();

            return locationsData.Locations.First(l => l.UserID == userId).FavoriteGames;
        }

        private string GetUserGame(int userId)
        {
            var gamesJson = System.IO.File.ReadAllText(GAMES_FILE_PATH);
            var gamesData = System.Text.Json.JsonSerializer.Deserialize<GameData>(gamesJson)
                ?? throw new NullReferenceException();
            Task.Delay(2000).Wait();
            return gamesData.Games.First(g => g.UserID == userId).FavoriteGames;
        }
    }
} 