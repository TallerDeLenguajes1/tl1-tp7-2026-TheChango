using System.Collections;
using EspacioCalculadora;

Console.WriteLine("menu de calculadora continua");
Console.WriteLine("ingrese el dato a trabajar: ");
Calculadora calculo = new Calculadora();
string info = Console.ReadLine();
string info2;
int conversion;
int.TryParse(info, out conversion);
  do
{
    int datoA;
    Console.WriteLine("ingrese una de las siguientes opciones:");
    Console.WriteLine("1- suma 2-resta 3-multiplicacion 4-division 5-limpiar 0-salir");
    info2 = Console.ReadLine();
    if (info2 == "1")
    {
      Console.WriteLine("ingrese numero a sumar");
      string info3 = Console.ReadLine();
      int.TryParse(info3, out datoA);
      Console.WriteLine(calculo.sumar(datoA));
    }
    
} while(info2 != "0");  
