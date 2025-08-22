using System;
using System.Collections.Generic;

public abstract class Vehiculo
{
    public abstract void Encender();
    public abstract void Conducir();
}

public class Carro : Vehiculo
{
    public override void Encender()
    {
        Console.WriteLine("El carro ha sido encendido con llave.");
    }

    public override void Conducir()
    {
        Console.WriteLine("Conduciendo el carro por la carretera.");
    }
}

public class Motocicleta : Vehiculo
{
    public override void Encender()
    {
        Console.WriteLine("La motocicleta ha sido encendida con botón.");
    }

    public override void Conducir()
    {
        Console.WriteLine("Conduciendo la motocicleta entre el tráfico.");
    }
}

class Program
{
    static void Main()
    {
        List<Vehiculo> vehiculos = new List<Vehiculo>
        {
            new Carro(),
            new Motocicleta()
        };

        foreach (var v in vehiculos)
        {
            v.Encender();
            v.Conducir();
            Console.WriteLine();
        }

        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadKey();
    }
}

