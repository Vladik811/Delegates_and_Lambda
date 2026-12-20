using Delegates_and_Lambda;

int choice = -1;
Console.WriteLine("1 - Add");
Console.WriteLine("2 - Sub");
Console.WriteLine("3 - Mul");
Console.WriteLine("4 - Div");
Console.Write("Select choice(1 -  4): ");
choice = Convert.ToInt32(Console.ReadLine());

switch (choice)
{
    case 1:
        Console.WriteLine(Add(4, 2, (a, b) => a + b));
        break;
    case 2:
        Console.WriteLine(Sub(4, 2, (a, b) => a - b));
        break;
    case 3:
        Console.WriteLine(Mul(4, 2, (a, b) => a * b));
        break;
    case 4:
        Console.WriteLine(Div(4, 2, (a, b) => a / b));
        break;
}

static int Add(int a, int b, MyDelegateWithParams deleg)
{
    return deleg(a, b);
}

static int Sub(int a, int b, MyDelegateWithParams deleg)
{
    return deleg(a, b);
}

static int Mul(int a, int b, MyDelegateWithParams deleg)
{
    return deleg(a, b);
}

static int Div(int a, int b, MyDelegateWithParams deleg)
{
    return deleg(a, b);
}