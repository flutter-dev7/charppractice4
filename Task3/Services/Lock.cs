using System;
using Task3.Interfaces;

namespace Task3.Services;

public class Lock : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Lock turn on");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Lock turn off");
    }
}
