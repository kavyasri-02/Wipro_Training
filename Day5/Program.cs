using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CustomExceptionDemo
{
    // Custom Exception Class
    public class DailyLimitExceededException : Exception
    {
        public DailyLimitExceededException(string message) : base(message)
        {
        }
    }

    // Business Logic Class
    public class BankAccount
    {
        private decimal dailyLimit = 1000;
        private decimal totalTransactionsToday = 0;

        public void MakeTransaction(decimal amount)
        {
            if (totalTransactionsToday + amount > dailyLimit)
            {
                throw new DailyLimitExceededException("Daily transaction limit exceeded.");
            }

            totalTransactionsToday += amount;
            Console.WriteLine($"Transaction of {amount} completed successfully.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount();

            try
            {
                account.MakeTransaction(400);
                account.MakeTransaction(300);
                account.MakeTransaction(500); // exceeds daily limit
            }
            catch (DailyLimitExceededException ex)
            {
                Console.WriteLine("Exception caught: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Program execution finished.");
            }
        }
    }
}
