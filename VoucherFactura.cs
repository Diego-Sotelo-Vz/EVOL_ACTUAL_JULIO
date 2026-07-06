using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace Proyecto_EDD
{
    public class VoucherFactura
    {
        public StringBuilder linea = new StringBuilder(); /*public para acceder desde otras ventanas lo que almacenea "linea"*/
                                                          /*StringBuilder  se utiliza para manipular cadenas de texto cuando se quiero realizar muchas cadenas de texto*/
                                                          /*mientas que string no se puede modificar una vez creada o declarada*/
                                                          /*StringBuilder() es para crear una instancia vacia de StringBuilder para que se almacene en la variable "linea"*/
        int maxCar = 80, cortar;
        public void EncabeazadoFactura()
        {
            linea.AppendLine("Placa Vehicular      |      Unidad de medida      |      Tarifa");
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void InfoConEncabezaddo(string placavehicular, string unidad, string tarifa)
        {
            linea.AppendLine("" + placavehicular + "      |      " + unidad + "      |      " + tarifa );
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void TextoIzquierda(string texto)
        {
            if (texto.Length > maxCar)
            {
                int caracteractual = 0;

                for (int longitudtexto = texto.Length; longitudtexto > maxCar; longitudtexto -= maxCar)
                {
                    linea.AppendLine(texto.Substring(caracteractual, maxCar));
                    caracteractual += maxCar;
                }
                linea.AppendLine(texto.Substring(caracteractual, texto.Length - caracteractual));
            }
            else
            {
                linea.AppendLine(texto);
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////

        public void TextoCentro(string texto)
        {
            if (texto.Length > maxCar)
            {
                int caracteractual = 0;

                for (int longitudtexto = texto.Length; longitudtexto > maxCar; longitudtexto -= maxCar)
                {
                    linea.AppendLine(texto.Substring(caracteractual, maxCar));
                    caracteractual += maxCar;
                }
                string espacios = "";
                int centrar = (maxCar - texto.Substring(caracteractual, texto.Length - caracteractual).Length) / 2;

                for (int i = 0; i < centrar; i++)
                {
                    espacios = "";
                }
                linea.AppendLine(espacios + texto.Substring(caracteractual, texto.Length - caracteractual));
            }
            else
            {
                string espacios = "";
                int centrar = (maxCar - texto.Length) / 2;

                for (int i = 0; i < centrar; i++)
                {
                    espacios = " ";
                }
                linea.AppendLine(espacios + texto);
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
    }
}

