using ProyectoFInal;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoFInal
{
    public partial class FormDetalle : Form
    {
        private string nombreReceta;
        CConexion objetoConexion = new CConexion();
        public FormDetalle(string nombre)
        {
            InitializeComponent();
            this.nombreReceta = nombre;
        }

        private void FormDetalle_Load(object sender, EventArgs e)
        {
            objetoConexion.obtenerDetallesReceta(nombreReceta, lblTitulo, txtIngredientes, txtPasos);
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
    