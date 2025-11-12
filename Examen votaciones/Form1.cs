using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen_votaciones
{
    public partial class Form1 : Form
    {
        Acciones acciones = new Acciones();

        Dictionary<string, int> estadosDisponibles;

        int totalDemocratas = 0;
        int totalRepublicanos = 0;

        const int VOTOS_PARA_GANAR = 270;

        public Form1()
        {
            InitializeComponent();
        }
      

        private void Form1_Load(object sender, EventArgs e)
        {

            PbKanye.Image = Image.FromFile("C:\\Users\\ron03\\source\\repos\\Examen votaciones\\Examen votaciones\\kanye west.jpg");
            

            PbTaylor.Image = Image.FromFile("C:\\Users\\ron03\\source\\repos\\Examen votaciones\\Examen votaciones\\Taylor votos.jpg");
            PbTaylor.SizeMode = PictureBoxSizeMode.StretchImage;

            estadosDisponibles = new Dictionary<string, int>(acciones.estados);
            Comboestados.DataSource = estadosDisponibles.Keys.ToList();

           
            Dvgdemocratas.Columns.Add("Estado", "Estado");
            Dvgdemocratas.Columns.Add("Votos", "Votos Electorales");
            Dvgdemocratas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Dvgdemocratas.RowHeadersVisible = false;

           
            DtvRepublicanos.Columns.Add("Estado", "Estado");
            DtvRepublicanos.Columns.Add("Votos", "Votos Electorales");
            DtvRepublicanos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DtvRepublicanos.RowHeadersVisible = false;
        }

        private void BtnagregarDemo_Click(object sender, EventArgs e)
        {
            AgregarEstado("Demócrata");
        }

        private void BtnAgregarrepu_Click(object sender, EventArgs e)
        {
            AgregarEstado("Republicano");
        }

        private void AgregarEstado(string partido)
        {
            if (Comboestados.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un estado antes de continuar.");
                return;
            }

            string estado = Comboestados.SelectedItem.ToString();
            int votos = estadosDisponibles[estado];

            if (partido == "Demócrata")
            {
                Dvgdemocratas.Rows.Add(estado, votos);
                totalDemocratas += votos;
               
            }
            else
            {
                DtvRepublicanos.Rows.Add(estado, votos);
                totalRepublicanos += votos;
                
            }

            estadosDisponibles.Remove(estado);
            Comboestados.DataSource = null;
            Comboestados.DataSource = estadosDisponibles.Keys.ToList();

          
            EvaluarGanador(true);
        }

        private void BtnEliminardemo_Click(object sender, EventArgs e)
        {
            if (Dvgdemocratas.CurrentRow != null)
            {
               
                string estado = Dvgdemocratas.CurrentRow.Cells[0].Value.ToString();
                int votos = Convert.ToInt32(Dvgdemocratas.CurrentRow.Cells[1].Value);

                
                Dvgdemocratas.Rows.Remove(Dvgdemocratas.CurrentRow);

               
                totalDemocratas -= votos;

               
                estadosDisponibles.Add(estado, votos);
                Comboestados.DataSource = null;
                Comboestados.DataSource = estadosDisponibles.Keys.ToList();

                MessageBox.Show($"El estado {estado} fue eliminado del conteo demócrata.");
            }
            else
            {
                MessageBox.Show("Selecciona una fila de la tabla demócrata para eliminar.");
            }

          
            EvaluarGanador(false);
        }

        private void BtnEliminarRepu_Click(object sender, EventArgs e)
        {
            if (DtvRepublicanos.CurrentRow != null)
            {
              
                string estado = DtvRepublicanos.CurrentRow.Cells[0].Value.ToString();
                int votos = Convert.ToInt32(DtvRepublicanos.CurrentRow.Cells[1].Value);

                
                DtvRepublicanos.Rows.Remove(DtvRepublicanos.CurrentRow);

               
                totalRepublicanos -= votos;

               
                estadosDisponibles.Add(estado, votos);
                Comboestados.DataSource = null;
                Comboestados.DataSource = estadosDisponibles.Keys.ToList();

                MessageBox.Show($"El estado {estado} fue eliminado del conteo republicanos.");
            }
            else
            {
                MessageBox.Show("Selecciona una fila de la tabla republicanos para eliminar.");
            }

           
            EvaluarGanador(false);
        }

        private void Btnreiniciar_Click(object sender, EventArgs e)
        {
            
            var confirmar = MessageBox.Show(
                "¿Deseas reiniciar la aplicación? Se eliminarán todas las asignaciones de estados.",
                "Confirmar reinicio",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes) return;

          
            Dvgdemocratas.Rows.Clear();
            DtvRepublicanos.Rows.Clear();

           
            totalDemocratas = 0;
            totalRepublicanos = 0;

          
            estadosDisponibles = new Dictionary<string, int>(acciones.estados);

          
            Comboestados.DataSource = null;
            Comboestados.DataSource = estadosDisponibles.Keys.ToList();
            if (Comboestados.Items.Count > 0) Comboestados.SelectedIndex = 0;

            
            MessageBox.Show("La aplicación se ha reiniciado correctamente.", "Reiniciado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btnmostrar_Click(object sender, EventArgs e)
        {
            
            RecalcularTotalesDesdeGrillas();

            string ganadorActual;
            if (totalDemocratas >= VOTOS_PARA_GANAR || totalRepublicanos >= VOTOS_PARA_GANAR)
            {
                // Si ya hay ganador definitivo, mostrar y salir
                if (totalDemocratas > totalRepublicanos)
                {
                    ganadorActual = $"Ganador: Demócratas con {totalDemocratas} votos electorales.";
                }
                else if (totalRepublicanos > totalDemocratas)
                {
                    ganadorActual = $"Ganador: Republicanos con {totalRepublicanos} votos electorales.";
                }
                else
                {
                    ganadorActual = $"Empate técnico: Demócratas {totalDemocratas} - Republicanos {totalRepublicanos}.";
                }

                MessageBox.Show(ganadorActual, "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Salir automáticamente porque hay ganador (al menos 270)
                Application.Exit();
                return;
            }

            
            if (totalDemocratas > totalRepublicanos)
            {
                ganadorActual = $"Va ganando: Demócratas ({totalDemocratas}) — Republicanos ({totalRepublicanos})";
            }
            else if (totalRepublicanos > totalDemocratas)
            {
                ganadorActual = $"Va ganando: Republicanos ({totalRepublicanos}) — Demócratas ({totalDemocratas})";
            }
            else
            {
                ganadorActual = $"Empate: Demócratas ({totalDemocratas}) — Republicanos ({totalRepublicanos})";
            }

            MessageBox.Show(ganadorActual, "Estado actual", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void RecalcularTotalesDesdeGrillas()
        {
            int sumaDemo = 0;
            int sumaRepu = 0;

            foreach (DataGridViewRow fila in Dvgdemocratas.Rows)
            {
                if (fila.IsNewRow) continue;
                int votos;
                if (fila.Cells[1].Value != null && Int32.TryParse(fila.Cells[1].Value.ToString(), out votos))
                {
                    sumaDemo += votos;
                }
            }

            foreach (DataGridViewRow fila in DtvRepublicanos.Rows)
            {
                if (fila.IsNewRow) continue;
                int votos;
                if (fila.Cells[1].Value != null && Int32.TryParse(fila.Cells[1].Value.ToString(), out votos))
                {
                    sumaRepu += votos;
                }
            }

            totalDemocratas = sumaDemo;
            totalRepublicanos = sumaRepu;
        }

        private void EvaluarGanador(bool exitIfWinner)
        {
            // Asegurar totales consistentes
            RecalcularTotalesDesdeGrillas();
    
            if (totalDemocratas >= VOTOS_PARA_GANAR || totalRepublicanos >= VOTOS_PARA_GANAR)
            {
                string mensaje;
                if (totalDemocratas > totalRepublicanos)
                {
                    mensaje = $"Ganaron los Demócratas con {totalDemocratas} votos electorales.";
                }
                else if (totalRepublicanos > totalDemocratas)
                {
                    mensaje = $"Ganaron los Republicanos con {totalRepublicanos} votos electorales.";
                }
                else
                {
                    mensaje = $"Empate técnico con {totalDemocratas} - {totalRepublicanos}.";
                }

                MessageBox.Show(mensaje, "Ganador definitivo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (exitIfWinner)
                {
                    Application.Exit();
                }
            }
        }
    }
}