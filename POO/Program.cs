using POO;

Vehiculos carro = new Vehiculos();

carro.encender();
carro.encenderLuces();

Console.WriteLine("Estado: " + carro.getEstado());
Console.WriteLine("Luces: " + carro.getEstadoLuces());

carro.acelerar(80);
carro.mover();

carro.frenar(30);

Console.WriteLine("Velocidad final: " + carro.getVelocidad() + " km/h");