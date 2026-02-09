using System;
using System.Collections.Generic;

public class Card
{
    private int value;
    private string suit;

    public static string[] Suits = {"Clubs", "Diamonds", "Hearts", "Spades"};
    public static int[] Values = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13};

    public Card(string suit, int value)
    {
        this.suit = suit;
        this.value = value;
    }

    public int GetValue()
    {
        return value;
    }

    public string GetSuit()
    {
        return suit;
    }

    public override string ToString()
    {
        string faceValue;

        if (value == 1) faceValue = "A";
        else if (value == 11) faceValue = "J";
        else if (value == 12) faceValue = "Q";
        else if (value == 13) faceValue = "K";
        else faceValue = value.ToString();

        return faceValue + " of " + suit;
    }
}
