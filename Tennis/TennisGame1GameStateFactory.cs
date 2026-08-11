using Tennis.Contracts;

namespace Tennis
{
    public  class TennisGame1GameStateFactory : ITennisGame1GameStateFactory
    {
        const int MinScoreForEndGame = 4;

        private readonly IGameState _normalGameState;
        private readonly IGameState _equalGameState;
        private readonly IGameState _endGameState;

        private readonly IPlayer _player1;
        private readonly IPlayer _player2;

        public TennisGame1GameStateFactory(IPlayer player1, IPlayer player2)
        {
            _player1 = player1;
            _player2 = player2;

            _normalGameState = new TennisGame1NormalGameState(player1, player2);
            _equalGameState = new TennisGame1EqualGameState(player1, player2);
            _endGameState = new TennisGame1EndGameState(player1, player2);
        }

        public IGameState GetState()
        {
            if (_player1.Score == _player2.Score)
                return _equalGameState;
            else if (_player1.Score >= MinScoreForEndGame || _player2.Score >= MinScoreForEndGame)
                return _endGameState;
            return _normalGameState;
        }
    }
}
