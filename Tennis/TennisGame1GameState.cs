using System.Collections.Generic;
using Tennis.Contracts;

namespace Tennis
{
    public abstract class TennisGame1GameState : IGameState
    {
        static readonly IDictionary<int, string> pointNames = new Dictionary<int, string>()
        {
             { 0, "Love" },
             { 1, "Fifteen" },
             { 2, "Thirty" },
             { 3, "Forty" }
        };

        protected readonly IPlayer _player1;
        protected readonly IPlayer _player2;


        protected TennisGame1GameState(IPlayer player1, IPlayer player2)
        {
            _player1 = player1;
            _player2 = player2;
        }

        public virtual string GetGameScore()
        {
            return PointName(_player1.Score) + "-" + PointName(_player2.Score);
        }

        protected static string PointName(int score)
        {
            return pointNames.TryGetValue(score, out var name)
                ? name
                : throw new System.InvalidOperationException(
                    $"Score {score} has no point name; scores of 4 or more must be described as Deuce, Advantage or Win.");
        }
    }
}
