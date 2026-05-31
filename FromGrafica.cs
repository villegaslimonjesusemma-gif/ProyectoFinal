using System;
using System.Windows.Forms;

namespace ProyectoFInal
{
    public partial class FromGrafica : Form
    {
        private bool detalleAbierto = false;
        CConexion objetoConexion = new CConexion();

        public FromGrafica()
        {
            InitializeComponent();
        }

        private void FromGrafica_Load(object sender, EventArgs e)
        {
            CargarLogicaGrafica();
            this.graficaTiempos.MouseClick += new MouseEventHandler(graficaTiempos_MouseClick);
        }

        private void CargarLogicaGrafica()
        {
            cmbFiltroGrafica.Items.Clear();
            objetoConexion.cargarCategoriasEnCombo(cmbFiltroGrafica);
            cmbFiltroGrafica.Items.Insert(0, "Todas");
            cmbFiltroGrafica.SelectedIndex = 0;
            objetoConexion.graficarTiemposPorCategoria(graficaTiempos, "Todas");
        }

        private void cmbFiltroGrafica_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFiltroGrafica.SelectedItem != null)
            {
                objetoConexion.graficarTiemposPorCategoria(graficaTiempos, cmbFiltroGrafica.SelectedItem.ToString());
            }
        }

        private void graficaTiempos_MouseClick(object sender, MouseEventArgs e)
        {
            if (detalleAbierto) return;

            var result = graficaTiempos.HitTest(e.X, e.Y);
            if (result.ChartElementType == System.Windows.Forms.DataVisualization.Charting.ChartElementType.DataPoint)
            {
                int indice = result.PointIndex;
                if (indice >= 0)
                {
                    // CORREGIDO DIRECTO: Buscamos la serie por su nombre dinámico exacto asignado por la base de datos
                    string nombrePlatillo = result.Series.Points[indice].AxisLabel;

                    if (!string.IsNullOrEmpty(nombrePlatillo))
                    {
                        detalleAbierto = true;
                        FormDetalle frmDetalle = new FormDetalle(nombrePlatillo);
                        frmDetalle.ShowDialog();
                        detalleAbierto = false;
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}