// See https://aka.ms/new-console-template for more information
Console.WriteLine("This is a demo class which is using User-made Libarary Class");

Calculate();
static void Calculate()
{
    Console.WriteLine("Enter the first number: ");
    int num1 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("Enter the second number: ");
    int num2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("The sum is: ");
    Console.WriteLine(ClassLibraryDemo.BasicCalculation.Add(num1, num2));
    Console.WriteLine("The difference is: ");
    Console.WriteLine(ClassLibraryDemo.BasicCalculation.Subtract(num1, num2));
    Console.WriteLine("The product is: ");
    Console.WriteLine(ClassLibraryDemo.BasicCalculation.Multiply(num1, num2));
    Console.WriteLine("The quotient is: ");
    try
    {
        Console.WriteLine(ClassLibraryDemo.BasicCalculation.Divide(num1, num2));
    }
    catch (DivideByZeroException ex)
    {
        Console.WriteLine(ex.Message);
    }
}
