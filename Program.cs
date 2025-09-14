using System;
using System.Collections.Generic;
using Cards2;

public class Die
{
    public int NumberOfSides { get; private set; }
    public int TopSide { get; private set; }

    private static readonly Random random = new Random();

    public Die()
    {
        NumberOfSides = 6;
    }

    public Die(int numberOfSides)
    {
        NumberOfSides = numberOfSides;
    }

    public int Roll()
    {
        TopSide = random.Next(1, NumberOfSides + 1);
        return TopSide;
    }
}

public class CardGame
{
    private const int PlayerCount = 4;
    private const int CardsPerPlayer = 13;

    public static void Main(string[] main)
    {
        Die die = new Die();
        int[] rolls = new int[PlayerCount];

        for (int i = 0; i < PlayerCount; i++)
        {
            rolls[i] = die.Roll();
            Console.WriteLine($"Player {i + 1} rolls {rolls[i]}");
        }

        int dealer = ChooseDealer(rolls, die);
        Console.WriteLine($"\nPlayer {dealer + 1} is the dealer");

        Deck deck = new Deck();
        deck.Shuffle();
        deck.Cut(26);

        Card[][] hands = DealHands(deck, dealer);

        Console.WriteLine($"\nHere are the decks for each player: \n");
        PrintHands(hands);
    }

    private static int ChooseDealer(int[] rolls, Die die)
    {
        int maxRoll = rolls[0];

        for (int i = 1; i < PlayerCount; i++)
        {
            if (rolls[i] > maxRoll)
            {
                maxRoll = rolls[i];
            }
        }

        int[] tiedPlayers = new int[PlayerCount];
        int tiedPlayerCount = 0;

        for (int i = 0; i < PlayerCount; i++)
        {
            if (rolls[i] == maxRoll)
            {
                tiedPlayers[tiedPlayerCount] = i;
                tiedPlayerCount++;
            }
        }

        if (tiedPlayerCount == 1)
        {
            return tiedPlayers[0];
        }

        Console.WriteLine($"\nThere is a tie, rerolling tied players...");

        while (true)
        {
            for (int i = 0; i < tiedPlayerCount; i++)
            {
                int playerIndex = tiedPlayers[i];
                rolls[playerIndex] = die.Roll();
                Console.WriteLine($"Player {playerIndex + 1} rerolled {rolls[playerIndex]}");
            }

            int roundMaxRoll = rolls[tiedPlayers[0]];

            for (int i = 1; i < tiedPlayerCount; i++)
            {
                int playerIndex = tiedPlayers[i];

                if (rolls[playerIndex] > roundMaxRoll)
                {
                    roundMaxRoll = rolls[playerIndex];
                }
            }

            int newTiedCount = 0;

            for (int i = 0; i < tiedPlayerCount; i++)
            {
                int playerIndex = tiedPlayers[i];

                if (rolls[playerIndex] == roundMaxRoll)
                {
                    tiedPlayers[newTiedCount] = playerIndex;
                    newTiedCount++;
                }
            }

            tiedPlayerCount = newTiedCount;

            if (tiedPlayerCount == 1)
            {
                return tiedPlayers[0];
            }

            Console.WriteLine($"\nThere is a tie, rerolling tied players...");
        }
    }

    private static Card[][] DealHands(Deck deck, int dealer)
    {
        Card[][] hands = new Card[PlayerCount][];

        for (int i = 0; i < PlayerCount; i++)
        {
            hands[i] = new Card[CardsPerPlayer];
        }

        for (int round = 0; round < CardsPerPlayer; round++)
        {
            for (int step = 0; step < PlayerCount; step++)
            {
                int player = dealer + step;

                if (player >= PlayerCount)
                {
                    player = player - PlayerCount;
                }

                if (deck.Empty)
                {
                    return hands;
                }

                Card card = deck.TakeTopCard();

                if (card == null)
                {
                    return hands;
                }

                hands[player][round] = card;
            }
        }
        return hands;
    }

    private static void PrintHands(Card[][] hands)
    {
        for (int playerIndex = 0; playerIndex < PlayerCount; playerIndex++)
        {
            Console.WriteLine($"Player {playerIndex + 1}:");

            for (int cardIndex = 0; cardIndex < CardsPerPlayer; cardIndex++)
            {
                Card card = hands[playerIndex][cardIndex];
                Console.WriteLine($"  {card.Rank} of {card.Suit}");
            }

            Console.WriteLine();
        }
    }

}