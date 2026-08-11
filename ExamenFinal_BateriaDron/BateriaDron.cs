using System;
using System.Collections.Generic;
using System.Text;

namespace ExamenFinal_BateriaDron
{
    public class BateriaDron
    {
        //Se instancia el atributo de la clase, que es la carga actual de la batería y la constante. 
        private double cargaActual;
        private const double CAPACIDAD_MÁXIMA = 100.00;


       public BateriaDron()
        {
            cargaActual = CAPACIDAD_MÁXIMA;


        }

        //Método para saber cuánta carga tiene la batería. 
        public double ObtenerCarga()
        {
            return cargaActual;
        }

        //Método para consumir la energía. 
        public bool ConsumirEnergia(double cantidad)
        {
            if (cantidad<=0)
            {
                throw new ArgumentException("La cantidad a consumir debe ser un número positivo.");

            }
            
            if (cantidad>cargaActual)
            {
                return false;
            }

            cargaActual -= cantidad;
            return true;
        }

        //Método para recargar la batería. 
        public void RecargarBateria(double cantidad)
        {
            if (cantidad <=0)
            {
                throw new ArgumentException("La cantidad a recargar debe de ser un número positivo.");

                    
            }

            cargaActual += cantidad;
            if (cargaActual>CAPACIDAD_MÁXIMA)
            {
                cargaActual = CAPACIDAD_MÁXIMA;
            }
        }


    }
}
