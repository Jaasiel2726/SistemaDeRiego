using SistemaDeRiego;
using System;
using System.Collections.Generic; 
using System.Drawing;
using System.Globalization; 
using System.Text;
using System.Windows.Forms;

namespace SistemaDeRiego
{
    public class PantallaPlantio : Form
    {
        
        private readonly Dictionary<string, string> infoFrutas = new Dictionary<string, string>();
        private readonly Dictionary<string, string> infoVerduras = new Dictionary<string, string>();
        private readonly Label infoLabel;
        private readonly Label imageLabel;

        public PantallaPlantio()
        {
            this.Text = "Selección de Plantío";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Datos
            string[] frutas = { "Manzana", "Platano", "Fresa", "Naranja", "Mango" };
            string[] verduras = { "Lechuga", "Tomate", "Zanahoria", "Espinaca", "Pepino" };

            infoFrutas.Add("Manzana", "Temp: 18-22°C | Hum: 60-70%");
            infoFrutas.Add("Platano", "Temp: 24-28°C | Hum: 75-85%");
            infoFrutas.Add("Fresa", "Temp: 16-20°C | Hum: 80-90%");
            infoFrutas.Add("Naranja", "Temp: 20-25°C | Hum: 60-70%");
            infoFrutas.Add("Mango", "Temp: 25-30°C | Hum: 70-80%");

            infoVerduras.Add("Lechuga", "Temp: 15-18°C | Hum: 80-90%");
            infoVerduras.Add("Tomate", "Temp: 22-26°C | Hum: 60-70%");
            infoVerduras.Add("Zanahoria", "Temp: 16-20°C | Hum: 75-85%");
            infoVerduras.Add("Espinaca", "Temp: 10-15°C | Hum: 85-95%");
            infoVerduras.Add("Pepino", "Temp: 23-27°C | Hum: 70-80%");


           
            FondoPanel fondo = new FondoPanel("imagenes/fondo_plantio.jpg");
            fondo.Dock = DockStyle.Fill;

          
            FlowLayoutPanel leftPanel = new FlowLayoutPanel();
            leftPanel.Dock = DockStyle.Left; 
            leftPanel.FlowDirection = FlowDirection.TopDown;
            leftPanel.Width = 200;
            leftPanel.Padding = new Padding(20, 30, 20, 30);
            leftPanel.BackColor = Color.Transparent;

           
            ComboBox menuFrutas = new ComboBox();
            menuFrutas.Items.AddRange(frutas);
            menuFrutas.Width = 150;

            ComboBox menuVerduras = new ComboBox();
            menuVerduras.Items.AddRange(verduras);
            menuVerduras.Width = 150;

            leftPanel.Controls.Add(new Label { Text = "Frutas", AutoSize = true });
            leftPanel.Controls.Add(menuFrutas);
            leftPanel.Controls.Add(new Panel { Height = 20, Width = 1, BackColor = Color.Transparent });
            leftPanel.Controls.Add(new Label { Text = "Verduras", AutoSize = true });
            leftPanel.Controls.Add(menuVerduras);

            
            FondoPanel centerPanel = new FondoPanel("imagenes/fondo_plantio.jpg");
            centerPanel.Dock = DockStyle.Fill; 

            imageLabel = new Label { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
            infoLabel = new Label
            {
                Text = "Selecciona una fruta o verdura",
                Font = new Font("Arial", 18, FontStyle.Bold),
                Dock = DockStyle.Bottom, 
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 60,
                
            };

            centerPanel.Controls.Add(imageLabel);
            centerPanel.Controls.Add(infoLabel);

            fondo.Controls.Add(centerPanel);
            fondo.Controls.Add(leftPanel);   
            this.Controls.Add(fondo);

            // Eventos
            menuFrutas.SelectedIndexChanged += (s, e) => {
                string seleccion = menuFrutas.SelectedItem.ToString();
                mostrarInfo(seleccion, true);
            };
            menuVerduras.SelectedIndexChanged += (s, e) => {
                string seleccion = menuVerduras.SelectedItem.ToString();
                mostrarInfo(seleccion, false);
            };
        }

        private void mostrarInfo(string seleccion, bool esFruta)
        {
            string info = esFruta ? infoFrutas[seleccion] : infoVerduras[seleccion];
            string nombreArchivo = QuitarAcentos(seleccion.ToLower());

            try
            {
                Image imgOriginal = Image.FromFile($"imagenes/{nombreArchivo}.png");
                Image imgEscalada = new Bitmap(imgOriginal, new Size(200, 200));
                imageLabel.Image = imgEscalada;
                imageLabel.Text = "";
            }
            catch (Exception)
            {
                imageLabel.Image = null;
                imageLabel.Text = "Imagen no encontrada";
            }

            infoLabel.Text = $"Parámetros ideales para {seleccion}: {info}";
        }

       
        private string QuitarAcentos(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC).Replace("ñ", "n");
        }
    }
}