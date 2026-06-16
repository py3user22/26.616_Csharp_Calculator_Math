using nsCalculator616;





public class Program
{
    static void Main(string[] args)
    {
        int result1 = Calculator.Add(15500, 65200);
        int res2 = Calculator.Subtract(300000, 2200);
        int res3 = Calculator.Multiply(1000, 100);
        double res4 = Calculator.Divide(6500, 3);
        int res5 = Calculator.Modelo(100, 9);


        Console.WriteLine("The sum of 15500 + 65200 is: " + result1);    // 80700

        Console.WriteLine("\nThe sum of 300000 - 2200 is: " + res2);     // 297800

        Console.WriteLine("\nThe sum of 100 * 100 is: " + res3);         // 100000

        Console.WriteLine("\nThe sum of 6500 / 3 is: " + res4);          // 2166

        Console.WriteLine("\nThe sum of 100 % 9 is: " + res5);           // 1
    }
}

