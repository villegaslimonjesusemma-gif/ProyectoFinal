using ProyectoFInal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

// Alias del proyecto
using FormAgregarReceta = ProyectoFInal.FormAgregarReceta;
using CConexion = ProyectoFInal.CConexion;

namespace ProyectoFInal
{
    public partial class FromCategorias : Form
    {
        CConexion objetoConexion = new CConexion();
        private string ultimaTablaTocada = "";

        // ======================================================================
        // 🚀 TRUCO DE MEMORIA RAM AVANZADO (EVITA EL PARPADEO GRIS/BLANCO)
        // ======================================================================
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED - Dibuja controles de fondo hacia adelante en búfer
                return cp;
            }
        }

        public FromCategorias()
        {
            InitializeComponent();

            // Activa el doble búfer nativo para este formulario
            this.DoubleBuffered = true;

            // Forzamos selección por fila completa
            dgvCategorias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecetas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Carga inicial al abrir la pantalla
            cargarDatosTabla();
        }

        private void cargarDatosTabla()
        {
            objetoConexion.cargarCategorias(dgvCategorias);

            // Arranca limpio sin bloques azules automáticos
            dgvCategorias.ClearSelection();
            dgvRecetas.ClearSelection();
            ultimaTablaTocada = "";

            // MODIFICADO: Al cargar los datos base la primera vez, el cuadro derecho arranca oculto
            dgvRecetas.Visible = false;
        }

        private void ActualizarPantalla()
        {
            cargarDatosTabla();
            dgvRecetas.DataSource = null; // Limpia las recetas de la derecha
            dgvCategorias.ClearSelection();
            dgvRecetas.ClearSelection();

            // MODIFICADO: Al refrescar, se limpia la selección y vuelve a esconder el cuadro derecho
            dgvRecetas.Visible = false;
        }

        // === BOTÓN MODIFICAR (ABRE EL FORMULARIO DE AGREGAR/EDITAR) ===
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (ultimaTablaTocada == "RECETA" && dgvRecetas.SelectedRows.Count > 0)
            {
                if (dgvRecetas.SelectedRows[0].Cells[0].Value != null)
                {
                    string nombreReceta = dgvRecetas.SelectedRows[0].Cells[0].Value.ToString();

                    DialogResult respuesta = MessageBox.Show("¿Deseas modificar la receta '" + nombreReceta + "'?",
                        "Modificar Receta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (respuesta == DialogResult.Yes)
                    {
                        ProyectoFInal.FormAgregarReceta formEditar = new ProyectoFInal.FormAgregarReceta(nombreReceta);
                        formEditar.ShowDialog();
                        ActualizarPantalla();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, dale un clic a la Receta (tabla de la derecha) que deseas modificar primero.",
                    "Ninguna receta seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            cargarDatosTabla();
        }

        // CLIC EN CATEGORÍAS (Tabla Izquierda)
        private void dgvCategorias_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ultimaTablaTocada = "CATEGORIA";
                dgvRecetas.ClearSelection(); // Evita el doble azul inicial

                if (dgvCategorias.Rows[e.RowIndex].Cells[0].Value != null)
                {
                    string cat = dgvCategorias.Rows[e.RowIndex].Cells[0].Value.ToString();
                    objetoConexion.cargarRecetasPorCategoria(dgvRecetas, cat);
                }

                // Quitamos el azul automático que mete Windows Forms por defecto en la primera celda
                dgvRecetas.ClearSelection();

                // MODIFICADO: En cuanto se oprime una categoría, el cuadro de la derecha se vuelve visible
                dgvRecetas.Visible = true;
            }
        }

        // CLIC EN RECETAS (Tabla Derecha)
        private void dgvRecetas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ultimaTablaTocada = "RECETA";
                dgvCategorias.ClearSelection(); // Limpia la selección de la izquierda para mantener orden
            }
        }

        // === DOBLE CLIC EN RECETA: CONECTA DIRECTO CON TU FORMDETALLE ===
        private void dgvRecetas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvRecetas.Rows[e.RowIndex].Cells[0].Value != null)
            {
                string nombreReceta = dgvRecetas.Rows[e.RowIndex].Cells[0].Value.ToString();

                // Abrimos tu FormDetalle pasándole el nombre de la receta elegida
                FormDetalle pantallaDetalle = new FormDetalle(nombreReceta);
                pantallaDetalle.ShowDialog();

                ActualizarPantalla();
            }
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            ProyectoFInal.FormAgregarReceta nuevaventa = new ProyectoFInal.FormAgregarReceta();
            nuevaventa.ShowDialog();
            ActualizarPantalla();
        }

        // BOTÓN ELIMINAR 
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (ultimaTablaTocada == "RECETA" && dgvRecetas.SelectedRows.Count > 0)
            {
                if (dgvRecetas.SelectedRows[0].Cells[0].Value != null)
                {
                    string recetaAEliminar = dgvRecetas.SelectedRows[0].Cells[0].Value.ToString();

                    DialogResult resultado = MessageBox.Show("¿Seguro que deseas eliminar la receta '" + recetaAEliminar + "'?",
                        "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Yes)
                    {
                        objetoConexion.eliminarReceta(recetaAEliminar);
                        ActualizarPantalla();
                    }
                }
            }
            else if (ultimaTablaTocada == "CATEGORIA" && dgvCategorias.SelectedRows.Count > 0)
            {
                if (dgvCategorias.SelectedRows[0].Cells[0].Value != null)
                {
                    string categoriaAEliminar = dgvCategorias.SelectedRows[0].Cells[0].Value.ToString();

                    DialogResult resultado = MessageBox.Show("¿Seguro que deseas eliminar la categoría '" + categoriaAEliminar + "' y TODAS sus recetas asociadas?",
                        "¡ADVERTENCIA!", MessageBoxButtons.YesNo, MessageBoxIcon.Stop);

                    if (resultado == DialogResult.Yes)
                    {
                        objetoConexion.eliminarCategoria(categoriaAEliminar);
                        ActualizarPantalla();
                    }
                }
            }
            else
            {
                MessageBox.Show("Por favor, dale un clic a la Categoría o a la Receta que deseas borrar primero.",
                    "Ninguna fila seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnEstadisticas_Click(object sender, EventArgs e)
        {
            // 1. Creamos la instancia de tu formulario de gráficas
            FromGrafica ventanaGrafica = new FromGrafica();

            // 2. Lo mostramos en la pantalla de forma flotante
            ventanaGrafica.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}