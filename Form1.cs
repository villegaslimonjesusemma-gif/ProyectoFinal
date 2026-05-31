using System;
using System.Drawing;
using System.Windows.Forms;
using ProyectoFInal;

namespace ProyectoFInal
{
    public partial class Form1 : Form
    {
        // Instancia de tu clase de conexión
        CConexion miCocinero = new CConexion();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            FromCategorias ventana = new FromCategorias();
            ventana.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            text_BUSCAR.Visible = true;
            bTN_BUSCAR.Visible = true;


        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btn_categoria_Click(object sender, EventArgs e)
        {
            FromCategorias ventana = new FromCategorias();
            ventana.ShowDialog();

        }

        private void btn_salir_Click(object sender, EventArgs e)
        {
            // Preguntar al usuario si está seguro (Opcional pero recomendado)
            DialogResult resultado = MessageBox.Show("¿Deseas salir del Recetario?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit(); // Cierra toda la aplicación
            }
        }

        private void text_BUSCAR_TextChanged(object sender, EventArgs e)
        {

        }


        private void bTN_BUSCAR_Click(object sender, EventArgs e)
        {
            string nombre = text_BUSCAR.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Por favor, escribe el nombre de un platillo.");
                return;
            }

            try
            {
                FormDetalle ventana = new FormDetalle(nombre);
                miCocinero.obtenerDetallesReceta(nombre, ventana.lblTitulo, ventana.txtIngredientes, ventana.txtPasos);

                if (!string.IsNullOrEmpty(ventana.lblTitulo.Text) &&
                    ventana.lblTitulo.Text != "label1" &&
                    ventana.lblTitulo.Text != "LabelNombre")
                {
                    ventana.ShowDialog();

                    // --- ESTA ES LA LÍNEA QUE BUSCAS ---
                    // Borra el texto de la caja después de cerrar la ventana de resultados
                    text_BUSCAR.Clear();
                }
                else
                {
                    MessageBox.Show("La receta '" + nombre + "' no existe en el sistema.",
                                    "Sin coincidencias", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Opcional: si no se encontró, también puedes borrarlo para que lo intente de nuevo
                    text_BUSCAR.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }
    }
}

    
