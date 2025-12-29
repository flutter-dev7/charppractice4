using System;
using Task3.Interfaces;

namespace Task3.Services;

public class Lamp : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Lamp turn on");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Lamp turn off");
    }
}
