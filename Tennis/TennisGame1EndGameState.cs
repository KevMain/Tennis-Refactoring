using System;
using Tennis.Contracts;

namespace Tennis
{
    public class TennisGame1EndGameState : TennisGame1GameState
    {
        public TennisGame1EndGameState(IPlayer player1, IPlayer player2)
            : base(player1, player2)
        {

        }

        public override string GetGameScore()
        {
            var scoreDifference = _player1.Score - _player2.Score;
            var leader = scoreDifference > 0 ? _player1 : _player2;

            return Math.Abs(scoreDifference) == 1
                ? $"Advantage {leader.Name}"
                : $"Win for {leader.Name}";
        }
    }
}
