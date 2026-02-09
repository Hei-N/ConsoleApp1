using System;
using System.Collections.Generic;

public class Board
{
    private List<Card> boardCards = new List<Card>();

    public void DealInitial(Deck deck)
    {
        for (int i = 0; i < 9; i++)
        {
            boardCards.Add(deck.DealCard());
        }
    }

    public void DisplayBoard()
    {
        for (int i = 0; i < boardCards.Count; i++)
        {
            Console.WriteLine(i + ": " + boardCards[i]);
        }
    }

    public bool IsPairSum11(int i, int j)
    {
        return boardCards[i].Value + boardCards[j].Value == 11;
    }

    public void RemovePair(int i, int j, Deck deck)
    {
        boardCards[i] = deck.DealCard();
        boardCards[j] = deck.DealCard();
    }
}
