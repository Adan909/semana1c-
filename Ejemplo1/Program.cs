internal class Program
{
    private static void Main(string[] args)
    {
        int x, y, suma;
        Console.WriteLine("Hello, World!");
        Console.WriteLine("Programa elaborado por: Adán");
        Console.Write("Digita un numero: ");
        x = Convert.ToInt32(Console.ReadLine());            
        Console.Write("Digita un numero: ");
        y = int.Parse(Console.ReadLine());
        suma = x + y;
        Console.WriteLine("La suma es:" + suma);


    }
}