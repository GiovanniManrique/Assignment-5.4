Console.Write("Input the size of the square matrix : ");

int size = int.Parse(Console.ReadLine()!);
int[,] matrix = new int[size, size];

Console.WriteLine("Input elements in the first matrix :");

for (int row = 0; row < size; row++)
{
    for (int column = 0; column < size; column++)
    {
        Console.Write($"element - [{row}],[{column}] : ");
        matrix[row, column] = int.Parse(Console.ReadLine()!);
    }
}

Console.WriteLine("The matrix is :");

for (int row = 0; row < size; row++)
{
    for (int column = 0; column < size; column++)
    {
        Console.Write(matrix[row, column] + " ");
    }

    Console.WriteLine();
}

int diagonalSum = 0;

for (int row = 0; row < size; row++)
{
    int column = size - 1 - row;
    diagonalSum += matrix[row, column];
}

Console.WriteLine($"Addition of the right Diagonal elements is :{diagonalSum}");
