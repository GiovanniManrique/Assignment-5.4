Console.Write("Input any number : ");

int number = int.Parse(Console.ReadLine()!);

Console.Write($"The digits in the number {number} are : ");
DisplayDigits(number);
Console.WriteLine();

static void DisplayDigits(int number)
{
    if (number < 10)
    {
        Console.Write(number + " ");
        return;
    }

    DisplayDigits(number / 10);
    Console.Write((number % 10) + " ");
}
