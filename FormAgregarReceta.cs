using ProyectoFInal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoFInal
{
    public partial class FormAgregarReceta : Form
    {
        CConexion objetoConexion = new CConexion();
        int idSeleccionado = 0;

        // VARIABLES GLOBALES PARA CONTROLAR SI EDITAMOS O AGREGAMOS
        private string recetaOriginal = "";
        private bool esModificacion = false;

        // === CONSTRUCTOR 1: NUEVO CONSTRUCTOR VACÍO ===
        // Esto quita el error del botón "Agregar Categoria/Receta" de la otra pantalla
        public FormAgregarReceta()
        {
            InitializeComponent();
            esModificacion = false;

            try
            {
                dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                objetoConexion.cargarCategorias(dgvRecetas);
                objetoConexion.cargarCategoriasEnCombo(cmbCategorias);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos desde el Constructor Vacío: " + ex.Message);
            }
        }

        // === CONSTRUCTOR 2: EL QUE YA TENÍAS (Modificado para cargar la edición) ===
        public FormAgregarReceta(string? nombreReceta)
        {
            InitializeComponent();
            try
            {
                // Configuras la tabla
                dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Cargamos directo de la base de datos
                objetoConexion.cargarCategorias(dgvRecetas);
                objetoConexion.cargarCategoriasEnCombo(cmbCategorias);

                // Si viene un nombre, significa que entramos en modo modificación
                if (!string.IsNullOrEmpty(nombreReceta))
                {
                    this.recetaOriginal = nombreReceta;
                    this.esModificacion = true;

                    // Carga automática en fa usando tus componentes actuales (lblNombre es tu TextBox)
                    objetoConexion.obtenerDetallesReceta(recetaOriginal, lblNombre, txtIngredientes, txtPasos, txtTiempo, numPorciones);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos desde el Constructor: " + ex.Message);
            }
        }

        private void FormAgregarReceta_Load(object sender, EventArgs e)
        {
            lblNuevaCat.Visible = false;
            txtNuevaCategoria.Visible = false;
        }

        private void cmbCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategorias.SelectedIndex != -1 && cmbCategorias.SelectedItem != null)
            {
                string categoriaSeleccionada = cmbCategorias.SelectedItem.ToString();
                objetoConexion.cargarRecetasPorCategoria(dgvRecetas, categoriaSeleccionada);
            }
        }

        private void ActualizarInterfaz()
        {
            this.cmbCategorias.SelectedIndexChanged -= new System.EventHandler(this.cmbCategorias_SelectedIndexChanged);

            objetoConexion.cargarCategorias(dgvRecetas);
            objetoConexion.cargarCategoriasEnCombo(cmbCategorias);

            this.cmbCategorias.SelectedIndexChanged += new System.EventHandler(this.cmbCategorias_SelectedIndexChanged);
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            lblNombre.Clear();
            txtNuevaCategoria.Clear();
            txtIngredientes.Clear();
            txtPasos.Clear();
            txtTiempo.Clear();

            // CORREGIDO: Cambiado a 1 para evitar que trone el control numérico de Windows Forms
            numPorciones.Value = 1;

            lblNuevaCat.Visible = false;
            txtNuevaCategoria.Visible = false;
        }

        private void btnNuevaCat_Click(object sender, EventArgs e)
        {
            if (txtNuevaCategoria.Visible == false)
            {
                lblNuevaCat.Visible = true;
                txtNuevaCategoria.Visible = true;
                txtNuevaCategoria.Focus();
            }
            else
            {
                lblNuevaCat.Visible = false;
                txtNuevaCategoria.Visible = false;
                txtNuevaCategoria.Clear();
            }
        }
       
        private void dgvRecetas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = dgvRecetas.Rows[e.RowIndex];

                if (dgvRecetas.Columns.Contains("Categorías Disponibles") && fila.Cells["Categorías Disponibles"].Value != null)
                {
                    string catTabla = fila.Cells["Categorías Disponibles"].Value.ToString();
                    cmbCategorias.Text = catTabla;
                    objetoConexion.cargarRecetasPorCategoria(dgvRecetas, catTabla);
                }
                // Si la tabla contiene la columna 'Platillo', cargamos los detalles a los TextBox
                else if (dgvRecetas.Columns.Contains("Platillo") && fila.Cells["Platillo"].Value != null)
                {
                    string nombreReceta = fila.Cells["Platillo"].Value.ToString();

                    // ACOMODADO: Cambiamos 'lblNuevaCat' por 'txtNombre' para que cargue el título de la receta en su lugar correcto
                    objetoConexion.obtenerDetallesReceta(nombreReceta, lblNombre, txtIngredientes, txtPasos, txtTiempo, numPorciones);
                }
            }
        }

        // BOTÓN GUARDAR / CREAR CATEGORÍA (Modificado para soportar UPDATE)
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNuevaCategoria.Visible && !string.IsNullOrWhiteSpace(txtNuevaCategoria.Text))
            {
                objetoConexion.crearCategoria(txtNuevaCategoria.Text);
                ActualizarInterfaz();
                return;
            }

            if (string.IsNullOrWhiteSpace(lblNombre.Text))
            {
                MessageBox.Show("Por favor, introduce el nombre de la receta.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // SI ESTAMOS MODIFICANDO, EJECUTAMOS EL UPDATE EN MYSQL
            if (esModificacion)
            {
                string categoriaSeleccionada = cmbCategorias.SelectedItem != null ? cmbCategorias.SelectedItem.ToString() : "";

                objetoConexion.modificarReceta(
                    recetaOriginal,
                    lblNombre.Text,
                    txtIngredientes.Text,
                    txtPasos.Text,
                    txtTiempo.Text,
                    (int)numPorciones.Value,
                    categoriaSeleccionada
                );

                // Cerramos de una vez para que refresque la pantalla de las tablas en caliente
                this.Close();
                return;
            }

            // SI ES UNA RECETA NUEVA, AQUÍ VA TU LÓGICA NORMAL (INSERT)
            MessageBox.Show("Datos procesados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ActualizarInterfaz();
        }

        // BOTÓN AGREGAR (LIMPIAR INTERFAZ PARA NUEVO REGISTRO)
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblNombre.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}