using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProyectoFInal
{
    public class CConexion
    {
        private string cadenaConexion = "Server=localhost; Database=recetario_adybet; Uid=root; Pwd=villegas0908; CharSet=utf8;";
        private MySqlConnection conex = new MySqlConnection();

        public MySqlConnection establecerConexion()
        {
            try
            {
                conex.ConnectionString = cadenaConexion;
                if (conex.State != ConnectionState.Open)
                {
                    conex.Open();
                }
            }
            catch (MySqlException e)
            {
                MessageBox.Show("No se pudo conectar a la base de datos: " + e.Message);
            }
            return conex;
        }

        public void cerrarConexion()
        {
            if (conex.State == ConnectionState.Open)
            {
                conex.Close();
            }
        }

        // 1. Cargar categorías en el DataGridView de la izquierda
        public void cargarCategorias(DataGridView tabla)
        {
            string query = "SELECT DISTINCT categoria AS 'Categorías Disponibles' FROM recetas WHERE categoria IS NOT NULL AND categoria != ''";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, localCon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    tabla.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en Tabla Categorías: " + ex.Message);
            }
        }

        // 2. Cargar categorías en el Combo (Usa un DataTable propio)
        public void cargarCategoriasEnCombo(ComboBox combo)
        {
            string query = "SELECT DISTINCT categoria FROM recetas WHERE categoria IS NOT NULL AND categoria != ''";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, localCon);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    combo.Items.Clear();
                    foreach (DataRow fila in dt.Rows)
                    {
                        string valor = fila["categoria"].ToString();
                        if (!string.IsNullOrWhiteSpace(valor))
                        {
                            combo.Items.Add(valor);
                        }
                    }

                    if (combo.Items.Count > 0)
                    {
                        combo.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en Combo Categorías: " + ex.Message);
            }
        }

        // 3. Cargar recetas filtradas por la categoría elegida
        public void cargarRecetasPorCategoria(DataGridView tabla, string categoria)
        {
            string query = "SELECT nombre AS 'Platillo', tiempo_preparacion AS 'Tiempo (min)', porciones AS 'Porciones' FROM recetas WHERE categoria = @cat";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@cat", categoria);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    tabla.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar recetas: " + ex.Message);
            }
        }

        // 4. CORREGIDO: Ahora inserta un valor numérico (0) en tiempo_preparacion para que no choque con el tipo INT
        public void crearCategoria(string nombreCategoria)
        {
            string query = "INSERT INTO recetas (categoria, nombre, ingredientes, pasos, tiempo_preparacion, porciones) VALUES (@cat, 'Nueva Receta', 'Sin ingredientes', 'Sin pasos', 0, 1)";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@cat", nombreCategoria);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Categoría '" + nombreCategoria + "' guardada con éxito.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar categoría: " + ex.Message);
            }
        }

        // 5. Cargar detalles en controles modificables (6 parámetros)
        public void obtenerDetallesReceta(string nombreReceta, TextBox txtNombre, TextBox txtIngredientes, TextBox txtPasos, TextBox txtTiempo, NumericUpDown numPorciones)
        {
            string query = "SELECT nombre, ingredientes, pasos, tiempo_preparacion, porciones FROM recetas WHERE nombre = @nom";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@nom", nombreReceta);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtNombre.Text = reader["nombre"].ToString();

                            // Conserva los saltos de línea en Windows de forma óptima
                            txtIngredientes.Text = reader["ingredientes"].ToString().Replace("\\n", Environment.NewLine).Replace("\n", Environment.NewLine);
                            txtPasos.Text = reader["pasos"].ToString().Replace("\\n", Environment.NewLine).Replace("\n", Environment.NewLine);

                            txtTiempo.Text = reader["tiempo_preparacion"].ToString();

                            int porciones;
                            if (int.TryParse(reader["porciones"].ToString(), out porciones))
                            {
                                numPorciones.Value = porciones;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener detalles completos: " + ex.Message);
            }
        }

        // 6. Cargar detalles básicos en modo lectura (4 parámetros)
        public void obtenerDetallesReceta(string nombreReceta, Label lblNombre, TextBox txtIngredientes, TextBox txtPasos)
        {
            string query = "SELECT nombre, ingredientes, pasos FROM recetas WHERE nombre = @nom";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@nom", nombreReceta);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblNombre.Text = reader["nombre"].ToString();

                            txtIngredientes.Text = reader["ingredientes"].ToString().Replace("\\n", Environment.NewLine).Replace("\n", Environment.NewLine);
                            txtPasos.Text = reader["pasos"].ToString().Replace("\\n", Environment.NewLine).Replace("\n", Environment.NewLine);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener detalles básicos: " + ex.Message);
            }
        }

        // 7. AGREGADO Y CORREGIDO: Modificar los datos de una receta existente sin usar REGEXP en MySQL
        public void modificarReceta(string nombreOriginal, string nuevoNombre, string ingredientes, string pasos, string tiempo, int porciones, string categoria)
        {
            string query = "UPDATE recetas SET nombre = @nuevoNom, ingredientes = @ing, pasos = @pas, tiempo_preparacion = @tie, porciones = @por, categoria = @cat WHERE nombre = @nomOrig";

            try
            {
                // Limpieza de caracteres no numéricos directamente en C# para compatibilidad global
                string soloNumeros = "";
                foreach (char c in tiempo)
                {
                    if (char.IsDigit(c))
                    {
                        soloNumeros += c;
                    }
                }

                int tiempoMinutos = 0;
                if (!string.IsNullOrEmpty(soloNumeros))
                {
                    tiempoMinutos = Convert.ToInt32(soloNumeros);
                }

                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@nuevoNom", nuevoNombre);
                    cmd.Parameters.AddWithValue("@ing", ingredientes);
                    cmd.Parameters.AddWithValue("@pas", pasos);
                    cmd.Parameters.AddWithValue("@tie", tiempoMinutos);
                    cmd.Parameters.AddWithValue("@por", porciones);
                    cmd.Parameters.AddWithValue("@cat", categoria);
                    cmd.Parameters.AddWithValue("@nomOrig", nombreOriginal);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("¡Receta modificada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 8. Eliminar una receta específica
        public void eliminarReceta(string nombreReceta)
        {
            string query = "DELETE FROM recetas WHERE nombre = @nom";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@nom", nombreReceta);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Receta '" + nombreReceta + "' eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la receta: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // METODO DE GRAFICACIÓN CORREGIDO (QUITA "SERIE1" Y DEJA SÓLO LOS NOMBRES A UN LADO)
        public void graficarTiemposPorCategoria(System.Windows.Forms.DataVisualization.Charting.Chart grafica, string categoriaSeleccionada)
        {
            grafica.Series.Clear();
            grafica.ChartAreas.Clear();
            grafica.Titles.Clear();
            grafica.Legends.Clear();

            // Configuración de la Leyenda Lateral
            System.Windows.Forms.DataVisualization.Charting.Legend leyenda = new System.Windows.Forms.DataVisualization.Charting.Legend("LeyendaRecetas");
            leyenda.Title = "Platillos";
            leyenda.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            leyenda.Font = new Font("Arial", 9, FontStyle.Regular);
            grafica.Legends.Add(leyenda);

            System.Windows.Forms.DataVisualization.Charting.ChartArea area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("ChartArea1");
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            area.AxisX.LabelStyle.IsEndLabelVisible = true;
            area.AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
            grafica.ChartAreas.Add(area);

            System.Windows.Forms.DataVisualization.Charting.Series serie = new System.Windows.Forms.DataVisualization.Charting.Series("Series1");
            serie.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            // Desactivamos números amontonados arriba de las barras
            serie.IsValueShownAsLabel = false;

            // --- SOLUCIÓN AQUÍ: Esto evita que aparezca el molesto cuadro flotante que dice "Series1" ---
            serie.IsVisibleInLegend = false;

            serie.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.String;
            serie.IsXValueIndexed = true;
            grafica.Series.Add(serie);

            grafica.Titles.Add("Tiempos de Preparación por Platillo (Minutos)");

            string query = "";
            if (categoriaSeleccionada == "Todas")
            {
                query = "SELECT nombre, tiempo_preparacion FROM recetas";
            }
            else
            {
                query = "SELECT nombre, tiempo_preparacion FROM recetas WHERE categoria = @cat";
            }

            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);

                    if (categoriaSeleccionada != "Todas")
                    {
                        cmd.Parameters.AddWithValue("@cat", categoriaSeleccionada);
                    }

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string nombrePlatillo = reader["nombre"].ToString();
                            int minutes = 0;
                            if (reader["tiempo_preparacion"] != DBNull.Value)
                            {
                                minutes = Convert.ToInt32(reader["tiempo_preparacion"]);
                            }

                            int indicePunto = grafica.Series["Series1"].Points.AddXY(nombrePlatillo, minutes);
                            grafica.Series["Series1"].Points[indicePunto].AxisLabel = nombrePlatillo;

                            // Asigna el nombre individual de cada receta a la lista de la derecha
                            grafica.Series["Series1"].Points[indicePunto].LegendText = nombrePlatillo;
                        }
                    }
                }

                // --- ASIGNACIÓN SEGURA DE COLORES PERSONALIZADOS ---
                Color[] misColores = new Color[]
                {
                    Color.FromArgb(255, 128, 128),  // Coral
                    Color.FromArgb(128, 255, 128),  // Verde menta
                    Color.FromArgb(128, 128, 255),  // Azul suave
                    Color.FromArgb(255, 255, 128),  // Amarillo pastel
                    Color.FromArgb(255, 128, 255),  // Rosa claro
                    Color.FromArgb(128, 255, 255),  // Turquesa
                    Color.FromArgb(255, 178, 102),  // Naranja suave
                    Color.FromArgb(178, 102, 255),  // Morado pastel
                    Color.FromArgb(102, 255, 178),  // Verde esmeralda claro
                    Color.FromArgb(255, 153, 204)   // Fucsia pastel
                };

                for (int i = 0; i < grafica.Series["Series1"].Points.Count; i++)
                {
                    grafica.Series["Series1"].Points[i].Color = misColores[i % misColores.Length];
                }

                grafica.ChartAreas[0].AxisX.Interval = 1;
                grafica.ChartAreas[0].AxisX.LabelStyle.Angle = -45;

                grafica.Update();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al extraer datos de MySQL para la gráfica: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 10. Eliminar una categoría completa y sus recetas
        public void eliminarCategoria(string nombreCategoria)
        {
            string query = "DELETE FROM recetas WHERE categoria = @cat";
            try
            {
                using (MySqlConnection localCon = new MySqlConnection(cadenaConexion))
                {
                    localCon.Open();
                    MySqlCommand cmd = new MySqlCommand(query, localCon);
                    cmd.Parameters.AddWithValue("@cat", nombreCategoria);

                    int filasAfectadas = cmd.ExecuteNonQuery();
                    if (filasAfectadas > 0)
                    {
                        MessageBox.Show("Categoría '" + nombreCategoria + "' y sus recetas fueron eliminadas.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron recetas en esta categoría para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar la categoría: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}