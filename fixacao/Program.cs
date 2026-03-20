double numerador, denominador;
Console.WriteLine("Informe o numerador: ");
try
{
    numerador = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("Informe o denominador: ");
    denominador = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("{0} / {1} = {2:F2}", numerador, denominador, numerador / denominador);
}
catch(FormatException)
{
    Console.WriteLine("Informe apenas números!");
}
catch (Exception e)
{
    Console.WriteLine(e.StackTrace);
}
finally
{
    Console.WriteLine("fim do bloco de tratamento de erro.");
}
Console.Read();