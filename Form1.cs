using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Repaso2
{
    public partial class Form1 : Form
    {
        string archivoClientes = "clientes.txt";
        string archivoVehiculos = "vehiculos.txt";
        string archivoAlquileres = "alquileres.txt";

        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarVehiculos();
            CargarAlquileres();
            CargarReporte();
        }


        private void btnGuardarVehiculo_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivoVehiculos))
                File.Create(archivoVehiculos).Close();

            List<Vehiculo> lista = LeerVehiculos();

            foreach (var v in lista)
            {
                if (v.Placa == txtPlaca.Text)
                {
                    MessageBox.Show("El vehículo ya existe");
                    return;
                }
            }

            Vehiculo vehiculo = new Vehiculo()
            {
                Placa = txtPlaca.Text,
                Marca = txtMarca.Text,
                Modelo = txtModelo.Text,
                Color = txtColor.Text,
                PrecioKm = Convert.ToDouble(txtPrecioKm.Text)
            };

            string linea = vehiculo.Placa + "|" +
                           vehiculo.Marca + "|" +
                           vehiculo.Modelo + "|" +
                           vehiculo.Color + "|" +
                           vehiculo.PrecioKm;

            File.AppendAllText(archivoVehiculos, linea + Environment.NewLine);

            MessageBox.Show("Vehículo guardado");

            LimpiarVehiculo();
            CargarVehiculos();
        }

        private void btnGuardarVehiculo_Click_1(object sender, EventArgs e)
        {
            btnGuardarVehiculo_Click(sender, e);
        }

        private void btnRegistrarAlquiler_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivoAlquileres))
                File.Create(archivoAlquileres).Close();

            Alquiler alquiler = new Alquiler()
            {
                NitCliente = txtNit.Text,
                PlacaVehiculo = txtPlacaAlquiler.Text,
                FechaAlquiler = dtpAlquiler.Value,
                FechaDevolucion = dtpDevolucion.Value,
                Kilometros = Convert.ToInt32(txtKm.Text)
            };

            string linea = alquiler.NitCliente + "|" +
                           alquiler.PlacaVehiculo + "|" +
                           alquiler.FechaAlquiler.ToString("yyyy-MM-dd") + "|" +
                           alquiler.FechaDevolucion.ToString("yyyy-MM-dd") + "|" +
                           alquiler.Kilometros;

            File.AppendAllText(archivoAlquileres, linea + Environment.NewLine);

            MessageBox.Show("Alquiler registrado");

            txtNit.Clear();
            txtPlacaAlquiler.Clear();
            txtKm.Clear();

            CargarAlquileres();
            CargarReporte();
        }

        private void btnRegistrarAlquiler_Click_1(object sender, EventArgs e)
        {
            btnRegistrarAlquiler_Click(sender, e);
        }

        List<Cliente> LeerClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            if (!File.Exists(archivoClientes))
                return lista;

            foreach (var linea in File.ReadAllLines(archivoClientes))
            {
                var d = linea.Split('|');

                Cliente c = new Cliente()
                {
                    Nit = d[0],
                    Nombre = d[1],
                    Direccion = d[2]
                };

                lista.Add(c);
            }

            return lista;
        }

        List<Vehiculo> LeerVehiculos()
        {
            List<Vehiculo> lista = new List<Vehiculo>();

            if (!File.Exists(archivoVehiculos))
                return lista;

            foreach (var linea in File.ReadAllLines(archivoVehiculos))
            {
                var d = linea.Split('|');

                Vehiculo v = new Vehiculo()
                {
                    Placa = d[0],
                    Marca = d[1],
                    Modelo = d[2],
                    Color = d[3],
                    PrecioKm = Convert.ToDouble(d[4])
                };

                lista.Add(v);
            }

            return lista;
        }

        List<Alquiler> LeerAlquileres()
        {
            List<Alquiler> lista = new List<Alquiler>();

            if (!File.Exists(archivoAlquileres))
                return lista;

            foreach (var linea in File.ReadAllLines(archivoAlquileres))
            {
                var d = linea.Split('|');

                Alquiler a = new Alquiler()
                {
                    NitCliente = d[0],
                    PlacaVehiculo = d[1],
                    FechaAlquiler = Convert.ToDateTime(d[2]),
                    FechaDevolucion = Convert.ToDateTime(d[3]),
                    Kilometros = Convert.ToInt32(d[4])
                };

                lista.Add(a);
            }

            return lista;
        }

        void CargarClientes()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = LeerClientes();
        }

        void CargarVehiculos()
        {
            dgvVehiculos.DataSource = null;
            dgvVehiculos.DataSource = LeerVehiculos();
        }

        void CargarAlquileres()
        {
            dgvAlquileres.DataSource = null;
            dgvAlquileres.DataSource = LeerAlquileres();
        }

        void CargarReporte()
        {
            var clientes = LeerClientes();
            var vehiculos = LeerVehiculos();
            var alquileres = LeerAlquileres();

            var reporte = new List<object>();

            int mayorKm = 0;

            foreach (var a in alquileres)
            {
                var cliente = clientes.FirstOrDefault(c => c.Nit == a.NitCliente);
                var vehiculo = vehiculos.FirstOrDefault(v => v.Placa == a.PlacaVehiculo);

                if (cliente == null || vehiculo == null)
                    continue;

                double total = a.Kilometros * vehiculo.PrecioKm;

                reporte.Add(new
                {
                    Cliente = cliente.Nombre,
                    Marca = vehiculo.Marca,
                    Modelo = vehiculo.Modelo,
                    Color = vehiculo.Color,
                    FechaDevolucion = a.FechaDevolucion.ToShortDateString(),
                    TotalPagar = total
                });

                if (a.Kilometros > mayorKm)
                    mayorKm = a.Kilometros;
            }

            dgvReporte.DataSource = null;
            dgvReporte.DataSource = reporte;

            lblMayorKm.Text = "Mayor KM: " + mayorKm;
        }

        void LimpiarVehiculo()
        {
            txtPlaca.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtColor.Clear();
            txtPrecioKm.Clear();
        }

        private void dgvVehiculos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvAlquileres_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvReporte_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void label12_Click(object sender, EventArgs e)
        {
        }
    }
}