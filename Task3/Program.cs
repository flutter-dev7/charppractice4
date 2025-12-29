using Task3.Services;

Lamp lamp = new Lamp();
lamp.TurnOff();
lamp.TurnOn();

Thermostat thermostat = new Thermostat();
thermostat.TurnOff();
thermostat.TurnOn();


var loc = new Task3.Services.Lock();
loc.TurnOff();
loc.TurnOn();