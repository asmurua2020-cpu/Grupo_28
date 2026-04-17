public static void Restar(double a, double b)
{
    double resultado = a - b;
    Console.WriteLine($"Resta: {a} - {b} = {resultado}");
}
public static void Multiplicar(int a, int b)
{
    int resultado = a * b;
    Console.Write("Ingrese el primer número: ");
    int num1 = int.Parse(Console.ReadLine());

    Console.Write("Ingrese el segundo número: ");
    int num2 = int.Parse(Console.ReadLine());

    int resultado = num1 * num2;

    Console.WriteLine("El resultado es: " + resultado);
}