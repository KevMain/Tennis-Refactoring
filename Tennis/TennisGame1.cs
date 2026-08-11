using System.Collections.Generic;
using Tennis.Contracts;

namespace Tennis
{
    public class TennisGame1 : ITennisGame
    {
        private readonly Dictionary<string, Player> _playersByName;

        private readonly ITennisGame1GameStateFactory _gameStateFactory;

        public TennisGame1(string player1Name, string player2Name)
        {
            var player1 = new Player(player1Name);
            var player2 = new Player(player2Name);

            _playersByName = new() { [player1Name] = player1, [player2Name] = player2 };

            _gameStateFactory = new TennisGame1GameStateFactory(player1, player2);
        }

        public void WonPoint(string playerName) => _playersByName[playerName].WonPoint();

        public string GetScore() => _gameStateFactory.GetState().GetGameScore();
    }
}

