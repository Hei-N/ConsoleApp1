using System;

class Program
{
    static void Main()
    {
        Deck deck = new Deck();
        Board board = new Board();

        board.DealInitial(deck);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("ELEVENS");
            Console.WriteLine("Cards left in deck: " + deck.CardsLeft() + "\n");

            board.DisplayBoard();

            if (!board.HasLegalMove() && deck.IsEmpty())
            {
                Console.WriteLine("\nNo more legal moves and the deck is empty. Game over!");
                break;
            }

            Console.WriteLine("\nChoose a move:");
            Console.WriteLine("2 = remove 2 cards that sum to 11");
            Console.WriteLine("3 = remove J + Q + K");
            Console.WriteLine("q = quit");

            string choice = Console.ReadLine();

            if (choice == "q") break;

            if (choice == "2")
            {
                Console.Write("First index: ");
                if (!int.TryParse(Console.ReadLine(), out int a)) continue;

                Console.Write("Second index: ");
                if (!int.TryParse(Console.ReadLine(), out int b)) continue;

                if (board.IsPairSum11(a, b))
                {
                    board.RemovePair(a, b, deck);
                    Console.WriteLine("Good move!");
                }
                else
                {
                    Console.WriteLine("Invalid move.");
                }
            }
            else if (choice == "3")
            {
                Console.Write("First index: ");
                if (!int.TryParse(Console.ReadLine(), out int a)) continue;

                Console.Write("Second index: ");
                if (!int.TryParse(Console.ReadLine(), out int b)) continue;

                Console.Write("Third index: ");
                if (!int.TryParse(Console.ReadLine(), out int c)) continue;

                if (board.IsJQK(a, b, c))
                {
                    board.RemoveJQK(a, b, c, deck);
                    Console.WriteLine("Nice! Removed JQK.");
                }
                else
                {
                    Console.WriteLine("Invalid move.");
                }
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }

            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
}
