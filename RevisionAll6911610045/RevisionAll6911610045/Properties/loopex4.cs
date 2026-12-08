using System;

namespace Revisionall
{
    class loopex4
    {
        public void SumValidScores()
        {
            int total = 0;
            
            //use a loop to accept up to 5 scores
            for (int i = 1; i <= 5; i++)
            {
                Console.Write("Enter score " + i + ": ");
                int score = Convert.ToInt32(Console.ReadLine());

                //if score is 0, exit loop using break
                if (score == 0)
                {
                    //score++;
                    break;
                        }

                //if score is negative, skip using continue
                if (score < 0)
                {
                    
                    continue;
                        }

                //add valid score to total
                total += score;
            }

            //print total valid score
            Console.WriteLine("total score: {0}", total);
        }

        static void Main(string[] args)
        {
            //create ScoreCalculator object and call SumValidScores()
            loopex4 a = new loopex4();
            a.SumValidScores();

            Console.ReadLine();
        }
    }
}
