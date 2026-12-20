using Task2;

Console.WriteLine(Task(8, (a) => a * a));

static int Task(int a, DelegateWithParam deleg)
{
    return deleg(a);
}