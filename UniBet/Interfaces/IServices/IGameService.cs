using UniBet.DTOs;
using UniBet.Entities;

namespace UniBet.Interfaces.IServices
{
    public interface IGameService
    {
        public void CreateGame(GameDTO createGame);
        public Game GetGameData(int Id);
        public List<Game> GetAllGames();
        public void EditGame(int Id, GameDTO editGame);
        public void DeleteGame(int Id);
    }
}
