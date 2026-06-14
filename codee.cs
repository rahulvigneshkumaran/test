using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BugTestProject
{
    public class Calculator
    {
        // Bug 1: Division by zero is not handled
        public int Divide(int a, int b)
        {
            return a / b;
        }


        // Bug 2: Wrong calculation logic
        public int CalculateTotal(int price, int quantity)
        {
            int total = price - quantity;   // Bug: should be multiplication
            return total;
        }


        // Bug 3: Null reference exception
        public string GetUserName(User user)
        {
            return user.Name.ToUpper();
        }


        // Bug 4: Incorrect condition
        public bool IsEligible(int age)
        {
            if (age > 18)
            {
                return false;   // Bug: logic reversed
            }

            return true;
        }


        // Bug 5: Resource leak (File not closed)
        public string ReadFile(string path)
        {
            StreamReader reader = new StreamReader(path);

            string data = reader.ReadToEnd();

            return data;
        }


        // Bug 6: Async method blocking issue
        public string GetData()
        {
            Task<string> task = FetchData();

            return task.Result;   // Bug: can cause deadlock
        }


        private async Task<string> FetchData()
        {
            await Task.Delay(1000);

            return "Data Loaded";
        }


        // Bug 7: Collection modification during iteration
        public void RemoveUsers(List<string> users)
        {
            foreach (var user in users)
            {
                if(user == "Admin")
                {
                    users.Remove(user);
                }
            }
        }


        // Bug 8: Wrong exception handling
        public void Process()
        {
            try
            {
                int x = 10 / 0;
            }
            catch(Exception)
            {
                Console.WriteLine("Error");
            }
        }
    }


    public class User
    {
        public string Name { get; set; }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();

            Console.WriteLine(
                calculator.Divide(10,2)
            );

            Console.WriteLine(
                calculator.CalculateTotal(100,5)
            );
        }
    }
}
