using Tennis.Contracts;

namespace Tennis
{
    public class TennisGame1NormalGameState : TennisGame1GameState
    {
        public TennisGame1NormalGameState(IPlayer player1, IPlayer player2) 
            : base(player1, player2)
        {

        }
    }
}
