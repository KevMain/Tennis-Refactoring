using Tennis.Contracts;

namespace Tennis
{
    public class TennisGame1EqualGameState : TennisGame1GameState
    {
        public TennisGame1EqualGameState(IPlayer player1, IPlayer player2)
            : base(player1, player2)
        {

        }

        public override string GetGameScore()
        {
            return _player1.Score >= 3
                ? "Deuce"
                : PointName(_player1.Score) + "-All";
        }
    }
}
