using System;

class SimpleInterestCalculator
{
    static void Main()
    {
        Console.WriteLine("Simple Interest Calculator");

        Console.Write("Enter Principal Amount: ");
        double principal = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Rate of Interest (%): ");
        double rate = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter Time (Years): ");
        double time = Convert.ToDouble(Console.ReadLine());

        // Calculate Simple Interest
        double simpleInterest = (principal * rate * time) / 100;

        Console.WriteLine("\n----- Result -----");
        Console.WriteLine("Principal: " + principal);
        Console.WriteLine("Rate: " + rate + "%");
        Console.WriteLine("Time: " + time + " years");
        Console.WriteLine("Simple Interest: " + simpleInterest);
    }
}
