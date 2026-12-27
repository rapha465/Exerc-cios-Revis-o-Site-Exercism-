using System.Collections.Generic;
using System.Linq;

public static class Camicia
{
    public enum GameStatus
    {
        Finished,
        Loop
    }

    public record GameResult(
        GameStatus Status, int Tricks, int Cards);

    private static int GetValue(string card)
    {
        return card switch
        {
            "J" => 1,
            "Q" => 2,
            "K" => 3,
            "A" => 4,
            _ => 0
        };
    }

    public static GameResult SimulateGame(
        string[] playerA, string[] playerB)
    {
        var decks = new[]
        {
            new Queue<int>(playerA.Select(GetValue)),
            new Queue<int>(playerB.Select(GetValue))
        };

        var pile = new List<int>();
        var history = new HashSet<string>();

        var turn = 0;
        var penalty = 0;
        var cards = 0;
        var tricks = 0;

        while (true)
        {
            if (pile.Count == 0)
            {
                var state =
                    $"{string.Join(",", decks[0])}|" +
                    $"{string.Join(",", decks[1])}|{turn}";

                if (!history.Add(state))
                {
                    return new GameResult(
                        GameStatus.Loop, tricks, cards);
                }
            }

            if (decks[turn].Count == 0)
            {
                if (pile.Count > 0)
                {
                    tricks++;
                }

                return new GameResult(
                    GameStatus.Finished, tricks, cards);
            }

            var card = decks[turn].Dequeue();

            pile.Add(card);
            cards++;

            if (card > 0)
            {
                penalty = card;
                turn = 1 - turn;
            }
            else if (penalty > 0)
            {
                penalty--;

                if (penalty == 0)
                {
                    turn = 1 - turn;

                    foreach (var item in pile)
                    {
                        decks[turn].Enqueue(item);
                    }

                    pile.Clear();
                    tricks++;

                    if (decks[0].Count == 0 ||
                        decks[1].Count == 0)
                    {
                        return new GameResult(
                            GameStatus.Finished, tricks, cards);
                    }
                }
            }
            else
            {
                turn = 1 - turn;
            }
        }
    }
}




