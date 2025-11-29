using SistemaDeRiego;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaDeRiego    
{
    public class PantallaPrincipal : Form
    {
        private Label valorLabel; 

        public PantallaPrincipal()
        {
            this.Text = "Monitor de Parámetros";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            FlowLayoutPanel topPanel = new FlowLayoutPanel();
            topPanel.Dock = DockStyle.Top;
            topPanel.Height = 40; 
            topPanel.FlowDirection = FlowDirection.LeftToRight; 
            topPanel.BackColor = Color.LightGray;

            Button btnTemp = new Button { Text = "Temperatura" };
            Button btnHum = new Button { Text = "Humedad" };
            Button btnNivel = new Button { Text = "Nivel del Tanque" };
            Button btnPlantio = new Button { Text = "Plantío" };

           
            FondoPanel centerPanel = new FondoPanel("imagenes/fondo_bienvenido.png");
            centerPanel.Dock = DockStyle.Fill; 

            TableLayoutPanel layoutLogo = new TableLayoutPanel();
            layoutLogo.Dock = DockStyle.Fill;
            layoutLogo.BackColor = Color.Transparent;
            layoutLogo.ColumnCount = 1;
            layoutLogo.RowCount = 2;
            layoutLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 70F)); 
            layoutLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 30F)); 

           
            Image imagenOriginal = Image.FromFile("imagenes/logo.png");
            Image imagenEscalada = new Bitmap(imagenOriginal, new Size(300, 300));

            Label logo = new Label();
            logo.Image = imagenEscalada;
            logo.Size = new Size(300, 300);
            logo.Anchor = AnchorStyles.None; 
            logo.BackColor = Color.Transparent;

            valorLabel = new Label();
            valorLabel.Font = new Font("Arial", 26, FontStyle.Bold);
            valorLabel.Anchor = AnchorStyles.Top;
            valorLabel.TextAlign = ContentAlignment.TopCenter;
            valorLabel.AutoSize = true;
            valorLabel.BackColor = Color.Transparent;


            btnTemp.Click += (s, e) => {
                // 1. Llama a la BD para el último valor de 'porcen_temp'
                float tempActual = Conexion.ObtenerUltimoValor("porcen_temp");

                // 2. Prepara el número para mostrarlo
                int tempEntero = (int)Math.Round(tempActual);

                // 3. Usa el valor real (tempActual) en la interfaz
                actualizarValor($"Temperatura: {tempActual:F1}°C");
                new VentanaTemperatura(tempEntero).Show();
            };

            btnHum.Click += (s, e) => {
                // 1. Llama a la BD para el último valor de 'porcen_humedad'
                float humActual = Conexion.ObtenerUltimoValor("porcen_humedad");

                // 2. Prepara el número
                int humEntero = (int)Math.Round(humActual);

                // 3. Usa el valor real (humActual) en la interfaz
                actualizarValor($"Humedad: {humActual:F1}%");
                new VentanaHumedad(humEntero).Show();
            };
            btnNivel.Click += (s, e) => new NivelAgua(75).Show();
            btnPlantio.Click += (s, e) => new PantallaPlantio().Show();
            // Añadir controles
            topPanel.Controls.Add(btnTemp);
            topPanel.Controls.Add(btnHum);
            topPanel.Controls.Add(btnNivel);
            topPanel.Controls.Add(btnPlantio);

            layoutLogo.Controls.Add(logo, 0, 0);
            layoutLogo.Controls.Add(valorLabel, 0, 1);

            centerPanel.Controls.Add(layoutLogo);

            this.Controls.Add(centerPanel); 
            this.Controls.Add(topPanel);  

            actualizarValor("Temperatura: 22°C");
        }

        private void actualizarValor(string valor)
        {
            valorLabel.Text = valor;
            valorLabel.ForeColor = Color.White;
        }
    }
}