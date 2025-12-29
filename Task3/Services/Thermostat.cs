using System;
using Task3.Interfaces;

namespace Task3.Services;

public class Thermostat : IDevice
{
    public void TurnOff()
    {
        System.Console.WriteLine("Thermostat turn on");
    }

    public void TurnOn()
    {
        System.Console.WriteLine("Thermostat turn off");
    }
}
