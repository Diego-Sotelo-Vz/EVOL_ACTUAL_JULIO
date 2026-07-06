using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Proyecto_EDD
{
    internal class ListaDoblementeEnlazada
    {
        Form_Sistema Form2;
        private Nodo primero = new Nodo();
        private Nodo ultimo = new Nodo();
        public ListaDoblementeEnlazada(Form_Sistema form)
        {
            primero = null;
            ultimo = null;
            Form2 = form;
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void desplegar(ListView list, ComboBox unidad, ComboBox metodopago)
        {
            Nodo actual = new Nodo();
            actual = primero;
            while (actual != null)
            {
                ListViewItem lista = new ListViewItem(actual.Placa);
                lista.SubItems.Add(actual.Fecha.ToShortDateString());
                lista.SubItems.Add(actual.Hora.ToString());
                lista.SubItems.Add(unidad.Items[actual.Unidad].ToString());
                lista.SubItems.Add(actual.Tarifa.ToString("F2"));
                lista.SubItems.Add(metodopago.Items[actual.Metodopago].ToString());
                lista.SubItems.Add(actual.Descuento.ToString("F2"));
                lista.SubItems.Add(actual.Tarifatotal.ToString("F2"));
                list.Items.Add(lista);
                actual = actual.Siguiente;
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void Listar(string placa, DateTime fecha, TimeSpan hora, ComboBox unidad, double tarifa, ComboBox metodopago, double descuento, double tarifatotal)
        {
            Nodo nuevo = new Nodo();
            nuevo.Placa = placa;
            nuevo.Fecha = fecha;
            nuevo.Hora = hora;
            nuevo.Unidad = unidad.SelectedIndex;
            nuevo.Tarifa = tarifa;
            nuevo.Metodopago = metodopago.SelectedIndex;
            nuevo.Descuento = descuento;
            nuevo.Tarifatotal = tarifatotal;
            Nodo actual = new Nodo();
            actual = primero;
            bool banderita = false;
            string buscado = placa;
            while (actual != null && banderita == false)
            {
                if (actual.Placa == placa)
                {
                    MessageBox.Show("La Placa Vehicular " + buscado + " ya existe en el Registro");
                    banderita = true;
                }
                actual = actual.Siguiente;
            }
            if (banderita == false)
            {
                nuevo.Siguiente = primero;
                primero = nuevo;
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void Reportar()
        {
            Nodo actual = new Nodo();
            actual = primero;
            int can = 0;
            while (actual != null)
            {
                actual = actual.Siguiente;
                can++;
            }
            if (can > 1)
                MessageBox.Show("Hay " + can + " vehiculos registrados dentro de nuestro software.");
            else if (can == 1)
                MessageBox.Show("Hay " + can + " vehiculo registrado dentro de nuestro software.");
            else
                MessageBox.Show("El registro no tiene datos.");
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void eliminar(string placa)
        {
            if (primero != null)
            {
                if (primero.Placa == placa)
                {
                    primero = primero.Siguiente;
                }
                else
                {
                    Nodo actual = primero;
                    while (actual.Siguiente != null)
                    {
                        if (actual.Siguiente.Placa == placa)
                        {
                            actual.Siguiente = actual.Siguiente.Siguiente;
                            break;
                        }
                        actual = actual.Siguiente;
                    }
                }
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void Limpiar(ListView list)
        {
            Nodo actual = new Nodo();
            actual = primero;
            if (primero == null)
            {
                MessageBox.Show("No hay nada que limpiar, Registro vacio.");
            }
            else
            {
                primero = null;
                ultimo = null;
                list.Items.Clear();
                MessageBox.Show("Registro Limpiado.");
            }
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public void Buscar(string numplaca)
        {
            Nodo actual = new Nodo();
            actual = primero;
            bool PlacaEncontrada = false;
            string buscar = numplaca;
            while (actual != null && PlacaEncontrada == false)
            {
                if (actual.Placa == buscar)
                {
                    MessageBox.Show("La placa vehicular " + buscar + " se encuentra en el Registro");
                    PlacaEncontrada = true;
                }
                actual = actual.Siguiente;
            }
            if (PlacaEncontrada == false)
                MessageBox.Show("La placa vehicular " + buscar + " no se encuentra en el Registro");
        }
        ////////////////////////////////////////////////////////////////////////////////////////////
        public double CalcularSumaTotalTarifas()
        {
            double sumaTotal = 0;
            Nodo actual = primero;
            while (actual != null)
            {
                sumaTotal += actual.Tarifatotal;
                actual = actual.Siguiente;
            }
            return sumaTotal;
        }
    }
}




