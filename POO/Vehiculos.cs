using System;

namespace POO
{
    public class Vehiculos
    {
        public string marca = "";
        public string modelo = "";
        public string anioFabricacion = "";
        public string color = "";
        public string matricula = "";
        public string tipo = "";
        public string maxVelocity = "";
        public bool esElectrico;
        public string placa = "";

        private bool estado;
        private bool lucesEncendidas;
        private int velocidadActual;

        public Vehiculos()
        {
            estado = false;
            lucesEncendidas = false;
            velocidadActual = 0;
        }

        public bool encender()
        {
            estado = true;
            return estado;
        }

        public bool apagar()
        {
            estado = false;
            velocidadActual = 0;
            return estado;
        }

        public string getEstado()
        {
            return estado ? "Encendido" : "Apagado";
        }

        public void encenderLuces()
        {
            lucesEncendidas = true;
        }

        public void apagarLuces()
        {
            lucesEncendidas = false;
        }

        public string getEstadoLuces()
        {
            return lucesEncendidas ? "Encendidas" : "Apagadas";
        }

        public void acelerar(int velocidad)
        {
            if (estado)
            {
                velocidadActual += velocidad;
                Console.WriteLine("Acelerando a " + velocidadActual + " km/h");
            }
            else
            {
                Console.WriteLine("Primero debes encender el vehículo.");
            }
        }

        public void frenar(int velocidad)
        {
            velocidadActual -= velocidad;

            if (velocidadActual < 0)
            {
                velocidadActual = 0;
            }

            Console.WriteLine("Velocidad actual: " + velocidadActual + " km/h");
        }

        public void mover()
        {
            if (estado && velocidadActual > 0)
            {
                Console.WriteLine("El vehículo está en movimiento.");
            }
            else
            {
                Console.WriteLine("El vehículo está detenido.");
            }
        }

        public int getVelocidad()
        {
            return velocidadActual;
        }
    }
}