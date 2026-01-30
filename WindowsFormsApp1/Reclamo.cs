using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;

namespace WindowsFormsApp1
{
    public partial class Reclamo: Form
    {
        private Persona usuariologueado;

        private List<Producto> productos = new List<Producto>();

        private List<Comprador> compradores = new List<Comprador>();

        private List<Vendedor> vendedores = new List<Vendedor>();
        private List<Persona> usuarios = new List<Persona>();

        public Reclamo(Persona usuario, List<Persona> listausuarios)
        {
            InitializeComponent();
            usuariologueado = usuario;
            usuarios = listausuarios;
            IdiomaHelper.Aplicar(this);
        }

        private void SeleccionReclamo()
        {
            string seleccion;

            AlmacenReclamos reclamos = new AlmacenReclamos();

            if(rbDefectuoso.Checked == true)
            {
                seleccion = "producto defectuoso";
            }
            else if(rbNoRecibido.Checked == true)
            {
                seleccion = "producto no recibido";
            }
            else if(rbTarde.Checked == true)
            {
                seleccion = "entrega de producto tardía";
            }
            else if(rbTerminos.Checked == true)
            {
                seleccion = "producto fuera de terminos";
            }
            else
            {
                seleccion = txtOtro.Text;
            }

            var seleccionado = CBProducto.SelectedItem as Producto;

            if (seleccionado == null) return;

            if (seleccionado._idproducto == -1)
            {
                string nuevoNombre = txtOtroProd.Text.Trim();

                if (string.IsNullOrEmpty(nuevoNombre))
                {
                    MessageBox.Show("Por favor, especifique el nombre del otro producto.");
                    return;
                }

                //Compara el nombre de los productos de la lista con el nuevo nombre ingresado
                var existente = productos.FirstOrDefault(p => p._nombree.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase));

                //Si el producto ya existe, actualiza su cantidad, de lo contrario, crea un nuevo producto
                if (existente != null)
                {
                    existente.cantidad += 1;
                    AlmacenProductos.ModificarProducto(existente);
                    MessageBox.Show("Producto existente, cantidad actualizada.");
                    // Asegurar que 'seleccionado' apunte al existente actualizado
                    seleccionado = existente;
                }
                else
                {
                    //Generar un nuevo ID seguido del ultimo ID
                    int nuevoID = productos.Where(p => p._idproducto > -1).Any()
                    ? productos.Where(p => p._idproducto > -1).Max(p => p._idproducto) + 1 : 1;
                    var nuevoProducto = new Producto(nuevoID, nuevoNombre, 1);
                    //Insertar antes de la opción "Otro producto"
                    productos.Insert(productos.Count - 1, nuevoProducto); 
                    AlmacenProductos.GuardarProducto(nuevoProducto);
                    MessageBox.Show("Nuevo producto agregado correctamente.");
                    // Importante: que 'seleccionado' apunte al producto recién creado (con su Id)
                    seleccionado = nuevoProducto;
                }
                txtOtroProd.Clear();
                //Deshabilitar el TextBox después de agregar
                txtOtroProd.Enabled = false; 
            }
            else
            {
                //Incrementar la cantidad del producto seleccionado
                seleccionado.cantidad += 1;
                //Guardar la lista actualizada
                AlmacenProductos.ModificarProducto(seleccionado); 
                MessageBox.Show("Producto seleccionado actualizado correctamente.");
            }

            CBProducto.DataSource = null;
            CBProducto.DataSource = productos;
            //Nombre del producto a mostrar
            CBProducto.DisplayMember = "_nombree";
            //Valor del producto (ID) a usar internamente
            CBProducto.ValueMember = "_idproducto"; 

            string usuario = usuariologueado.Usuario;

            //Asigna el vendedor con menos reclamos asignados
            var vendedorAsignado = vendedores.OrderBy(v => v.ReclamosAsignados.Count).FirstOrDefault();

            var comprador = compradores.FirstOrDefault(c => c.Usuario == usuario);


            if (comprador == null)
            {
                MessageBox.Show("No se encontró el comprador para el usuario actual.");
                return;
            }

            var reclamoNuevo = new ReclamoEscrito(
            usuario,
            seleccionado._nombree,
            vendedorAsignado != null ? vendedorAsignado.Usuario : string.Empty,
            seleccion,
            DTPFechaRecibo.Value,
            txtReclamo.Text,
            CBMedioDePago.Text,
            Convert.ToDecimal(txtImporte.Text),
            null
            );

            // Asignar el IdComprador
            reclamoNuevo.IdComprador = comprador.IdComprador;

            // Asignar IdProducto e IdVendedor explícitamente (evita insertar 0 o -1)
            reclamoNuevo.IdProducto = seleccionado._idproducto;
            reclamoNuevo.IdVendedor = vendedorAsignado?.IdVendedor ?? 0;

            if (reclamoNuevo.IdProducto <= 0)
            {
                MessageBox.Show("IdProducto inválido. Verifique la selección del producto antes de enviar el reclamo.");
                return;
            }

            if (reclamoNuevo.IdVendedor <= 0)
            {
                MessageBox.Show("No se pudo asignar un vendedor válido. Intente nuevamente.");
                return;
            }

            if (vendedorAsignado != null)
            {
                vendedorAsignado.ReclamosAsignados.Add(reclamoNuevo);
            }

            reclamos.GuardarReclamos(reclamoNuevo);

            //Asigna el reclamo al usuario que lo realizo
            var reclamosUsuario = AlmacenReclamos.CargarReclamos()
                    .Where(r => r.NombreComprador == usuariologueado.Usuario)
                    .ToList();

            foreach (var r in reclamosUsuario)
            {
                Console.WriteLine($"{r.Producto} - {r.TipoReclamo} - {r.DetalleReclamo} - {r.MedioDePago} - {r.Importe} - {r.FechaRecibo}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SeleccionReclamo();
        }

        private void Reclamo_Load(object sender, EventArgs e)
        {
            productos = AlmacenProductos.Cargar();

            productos.Add(new Producto(-1, "Otro producto (especificar)", 0));

            //Limpia la fuente de datos anterior
            CBProducto.DataSource = null; 
            CBProducto.DataSource = productos;
            CBProducto.DisplayMember = "_nombree";
            CBProducto.ValueMember = "_idproducto";

            CBMedioDePago.Items.AddRange(new string[]
            {
                 "Efectivo",
                 "Transferencia bancaria",
                 "Tarjeta de crédito",
                 "Tarjeta de débito",
                 "Mercado Pago",
                 "Otro"
            });
                            
            CBMedioDePago.SelectedIndex = 0;

            //cargar vendedores desde lista general de usuarios
            vendedores = usuarios.Where(p => p is Vendedor).Cast<Vendedor>().ToList();

            //cargar compradores desde lista general de usuarios
            compradores = usuarios.Where(p => p is Comprador).Cast<Comprador>().ToList();

            //carga reclamos del archivo
            var reclamos = AlmacenReclamos.CargarReclamos();

            //asocia reclamos al vendedor
            foreach (var v in vendedores)
            {
                v.ReclamosAsignados = reclamos
                    .Where(r => r.VendedorAsignado == v.Usuario)
                    .ToList();
            }
        }

        private void CBProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            var seleccionado = CBProducto.SelectedItem as Producto;

            if(seleccionado != null && seleccionado._idproducto == -1)
            {
                //Si se selecciona "Otro producto", habilitar el TextBox para especificar
                txtOtroProd.Enabled = true;
                lblOtroProd.Enabled = true;
                txtOtroProd.Focus();
            }
            else
            {
                //Si se selecciona un producto válido, deshabilitar el TextBox
                txtOtroProd.Enabled = false;
                //Limpiar el TextBox
                txtOtroProd.Text = string.Empty; 
                lblOtroProd.Enabled = false;
            }
        }
    }
}
