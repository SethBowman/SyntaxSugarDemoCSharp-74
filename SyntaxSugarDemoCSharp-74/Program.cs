namespace SyntaxSugarDemoCSharp_74;

class Program
{
    static void Main(string[] args)
    {
        //Explicit typing
        int number;
        
        //Inferred typing
        var myVariable = true;
        //Cannot just declare an inferred typed variable
        //var word;
        
        //Inline if (ternary operator)
        var age = 4;

        // if (age >= 18)
        // {
        //     Console.WriteLine("You're an adult.");
        // }
        // else
        // {
        //     Console.WriteLine("You're a minor.");
        // }

        Console.WriteLine(age >= 18 ? "You're an adult." : age < 5 ? "You're a child." : "You're a minor.");
        
        //string interpolation vs string concatenation
        var middleInitial = 'S';
        
        //interpolation
        Console.WriteLine($"Brandon {middleInitial} Bowman");
        
        //concatenation
        Console.WriteLine("Brandon" + " " + middleInitial + " " + "Bowman");
    }
}