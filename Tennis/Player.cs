using Tennis.Contracts;

namespace Tennis
{
    public class Player : IPlayer
    {
        private readonly string _playerName;
        private int _playerScore;

        public string Name => _playerName;

        public int Score => _playerScore;


        public Player(string name)
        {
            _playerName = name;
            _playerScore = 0;
        }

        public void WonPoint()
        {
            _playerScore += 1;
        }
    }
}
