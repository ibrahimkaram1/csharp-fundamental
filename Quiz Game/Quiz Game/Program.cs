using System;


namespace Quiz_Game
{
    internal class Program
    {
        private string[] _questions = new string[5];
        private string[] _answers = new string[5];
        private int _score = 0;
        private int _currentQuestionIndex = 0;
        private string _playerName;
        private bool _isGameOver = false;

        static void Main(string[] args)
        {
            Program program = new Program();
            program.InitializeGame();
            program.StartGame();
            program.DisplayScore();
            program.DisplayGoodbye();

        }
        private void InitializeGame()
        {
            Console.WriteLine("\t\t\t\t\t=================================");
            Console.WriteLine("\t\t\t\t\t====Welcome to the Quiz Game!====");
            Console.WriteLine("\t\t\t\t\t=================================");
            Console.Write("Please enter your name: ");
            _playerName = Console.ReadLine();
            _questions[0] = "What is the capital of France?";
            _answers[0] = "Paris";
            _questions[1] = "What is 2 + 2?";
            _answers[1] = "4";
            _questions[2] = "What is the largest planet in our solar system?";
            _answers[2] = "Jupiter";
            _questions[3] = "What is the boiling point of water?";
            _answers[3] = "100";
            _questions[4] = "Who wrote 'Romeo and Juliet'?";
            _answers[4] = "Shakespeare";
        }
        private void StartGame()
        {
            Console.WriteLine("\t\t\t\t\t========================================");
            Console.WriteLine($"\t\t\t\t\t====Let's start the quiz ya {_playerName} ====");
            Console.WriteLine("\t\t\t\t\t========================================");

            while (!_isGameOver)
            {
                Console.WriteLine($"Question {_currentQuestionIndex + 1}: {_questions[_currentQuestionIndex]}");
                Console.Write("Your answer: ");
                string playerAnswer = Console.ReadLine();
                if (playerAnswer.Equals(_answers[_currentQuestionIndex], StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Correct!");
                    _score++;
                }
                else
                {
                    Console.WriteLine($"Incorrect! The correct answer is: {_answers[_currentQuestionIndex]}\n\n");
                }

                _currentQuestionIndex++;
                if (_currentQuestionIndex >= _questions.Length)
                {
                    _isGameOver = true;
                }
            }
        }
        private void DisplayScore()
        {
            Console.WriteLine("\t\t\tFinal Result");
            Console.WriteLine("=====================================================================");

            if (_score == _questions.Length)
            {
                Console.WriteLine($"Congratulations {_playerName}, your final score is {_score} out of {_questions.Length}.");

                Console.WriteLine("The Result Is Excellent");
            }
            else if (_score >= _questions.Length / 2)
            {
                Console.WriteLine($"Congratulations {_playerName}, your final score is {_score} out of {_questions.Length}.");

                Console.WriteLine("The Result Is Pass");
            }
            else
            {
                Console.WriteLine($"Bad Luck {_playerName}, your final score is {_score} out of {_questions.Length}.");

                Console.WriteLine("The Result Is Faield");
            }
            Console.WriteLine("=====================================================================");

        }

        private void DisplayGoodbye()
        {
            Console.WriteLine("\n\n\t\t\t\t============================================");
            Console.WriteLine("\t\t\t\t====Thank you for playing the Quiz Game!====");
            Console.WriteLine("\t\t\t\t============================================");
           

        }    
    }
}
