namespace DiceRollGame
{
    class Program
    {
        static void Main(string[] args)
        {
            var game = new DiceGame();
            game.begin();
        }
    }

    class DiceGame
    {
        User _user=new User();
        Dice _dice=new Dice();
        int _lives;  // number of user guess

        public DiceGame(int lives=3)
        {
            _lives = lives;
        }

        public void begin()
        {
            do
            {
                Play();
            }
            while (WantToReplay());
        }

        bool Play()
        {
            int number = this._dice.Roll();

            for (int i = 1; i <= _lives; i++)
            {
                int guess = _user.Guess();
                if (IsUserGuessCorrect(guess, number))
                {
                    Win();
                    return true;
                }

                if(i!=_lives)
                    Console.WriteLine(GuideUser(guess, number));
            }

            Lose();
            return false;
        }

        string GuideUser(int guess, int number)
        {
            if (guess < number)
                return "too small";
            else
                return "too big";
        }

        bool WantToReplay()
        {
            Console.WriteLine("press ENTER to replay");
            var key=Console.ReadKey();
            if (key.Key == ConsoleKey.Enter)
                return true;
            else
                return false;
        }

        bool IsUserGuessCorrect(int guess, int number)
        {
            if(guess==number)
                return true;
            return false;
        }

        void Win()
        {
            Console.WriteLine("you won :)");
        }

        void Lose()
        {
            Console.WriteLine("you lost :(");
        }
    }

    class Dice
    {
        int _sides;

        public int Roll(int sides=6)
        {
            _sides = sides;
            var rand = new Random();
            return rand.Next(1, _sides + 1);
        }
    }

    class User
    {
        public int Guess()
        {
            do
            {
                Console.WriteLine("what is your guess?");
                string input = Console.ReadLine() ?? "";
                if (int.TryParse(input, out int guess))
                    return guess;
                Console.WriteLine("invalid input, try again");
            }
            while (true);
        }
    }
}