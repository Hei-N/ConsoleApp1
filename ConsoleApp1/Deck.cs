

using System;
using System.Collections.Generic;

public class Deck
{
    private List<Card> cards = new List<Card>();
    private Random rand = new Random();

    public Deck()
    {
        // Create 52 cards
        for (int i = 0; i < Card.Suits.Length; i++)
        {
            for (int j = 0; j < Card.Values.Length; j++)
            {
                cards.Add(new Card(Card.Suits[i], Card.Values[j]));
            }
        }

        Shuffle(); // Shuffle automatically when deck is created
    }

    public void Shuffle()
    {
        for (int i = 0; i < cards.Count; i++)
        {
            int r = rand.Next(cards.Count);
            Card temp = cards[i];
            cards[i] = cards[r];
            cards[r] = temp;
        }
    }

    public Card DealCard()
    {
        if (cards.Count == 0)
            return null;

        Card top = cards[0];
        cards.RemoveAt(0);
        return top;
    }

    public bool IsEmpty()
    {
        return cards.Count == 0;
    }

    public int CardsLeft()
    {
        return cards.Count;
    }
}
