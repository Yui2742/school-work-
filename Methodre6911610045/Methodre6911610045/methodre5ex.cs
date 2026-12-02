using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodRevision
{
    internal class methodre5ex
    {
        static void Main(string[] args)
        {
            IncomeExpense a = new IncomeExpense();
            //Create object IncomeExpense and call method totalsave
            a.totalsave();
            Console.ReadLine();
        }
        class IncomeExpense
        {
            public void totalsave()
            {
                //Ask user to type number of income
                Console.WriteLine("Enter number of income : ");
                int numIncome = Convert.ToInt32(Console.ReadLine());
               
                
                //Using loop to accept the income and find the total
                double totalIncome = 0;
                for (int i = 0; i < numIncome; i++)
                {
                    Console.WriteLine("Enter income " + (i + 1) + " : ");
                    totalIncome += Convert.ToInt32(Console.ReadLine());
                }
                


                //Print total income
                Console.WriteLine("Total income : " + totalIncome);


                //Ask user to type number of expense
                Console.WriteLine("Enter number of expense" + " : ");
                int numExpense = Convert.ToInt32(Console.ReadLine());


                //Using loop to accept the expense and find the total
                double totalExpense = 0;
                for (int i = 0; i < numExpense; i++)
                {
                    Console.WriteLine("Enter expense " + (i + 1) + " : ");
                    totalExpense += Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("Total expense : " + totalExpense);
                //Print total saving
                Console.WriteLine("Total : " + (totalIncome - totalExpense));
            }

        }
    }
}
