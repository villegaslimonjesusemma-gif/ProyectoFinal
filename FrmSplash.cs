using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO; // <--- AGREGADO: Necesario para validar que el video exista

namespace ProyectoFInal
{
    public partial class FrmSplash : Form
    {
        public FrmSplash()
        {
            InitializeComponent();
            // Evita que el formulario del Splash parpadee al arrancar
            this.DoubleBuffered = true;
        }

        private void FrmSplash_Load(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.stretchToFit = true;

            // Ruta original en tu entorno de desarrollo
            string rutaVideo = @"C:\poo\ACT.cLASES\ProyectoFInal\video\splash_video.mp4";

            // 🚀 TRUCO DE SEGURIDAD PARA TU MAESTRA: 
            // Si la maestra ejecuta el programa desde el ZIP, no tendrá tu carpeta en el disco C.
            // Con esto, si no encuentra la ruta fija, buscará el video en la carpeta local 'video' que publicamos.
            if (!File.Exists(rutaVideo))
            {
                rutaVideo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "video", "splash_video.mp4");
            }

            axWindowsMediaPlayer1.URL = rutaVideo;
            axWindowsMediaPlayer1.uiMode = "none";
            axWindowsMediaPlayer1.settings.setMode("loop", false);
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop(); // Evita que el reloj siga contando

            // 1. Creamos la ventana de nuestro recetario en memoria RAM
            Form1 menuPrincipal = new Form1();

            // 2. Activamos el doble búfer dinámicamente en el menú principal por si acaso
            // (Reemplaza 'Form1' si cambiaste el nombre de tu formulario principal)
            menuPrincipal.StartPosition = FormStartPosition.CenterScreen;

            // 3. Lo mostramos en pantalla (ya va pintado al 100%)
            menuPrincipal.Show();

            // 4. Forzamos a Windows a que dibuje el menú principal ¡YA! antes de quitar el Splash
            menuPrincipal.Refresh();

            // 5. Ahora que Form1 ya tapó la pantalla, escondemos el Splash sin parpadeos
            this.Hide();
        }
    }
}