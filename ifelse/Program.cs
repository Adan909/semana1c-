int calificacion;
Console.Write("Dime tu calificación: ");
calificacion = int.Parse(Console.ReadLine());

if (calificacion >= 90)
{
    Console.Write("Excelente");
}
else if (calificacion >= 80)
{
    Console.WriteLine("Bien");
}
else if (calificacion >= 70)
{
    Console.Write("Regular")
;
}
else
{
    Console.WriteLine("Necesita mejorar");
}