using SistemaDeRiego;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaDeRiego
{
    public class NivelAgua : Form
    {
        public NivelAgua(int nivelInicial)
        {
            this.Text = "Nivel del Tanque de Agua";
            this.Size = new Size(300, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow; 

            FondoPanel fondo = new FondoPanel("imagenes/fondo_nivel.png");
            fondo.Dock = DockStyle.Fill;

            NivelPanel panel = new NivelPanel(nivelInicial);

         
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, ColumnCount = 1, RowCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panel.Anchor = AnchorStyles.None;

            layout.Controls.Add(panel);
            fondo.Controls.Add(layout);
            this.Controls.Add(fondo);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // NivelAgua
            // 
            this.ClientSize = new System.Drawing.Size(826, 491);
            this.Name = "NivelAgua";
            this.ResumeLayout(false);

        }
    }

    public class VentanaTemperatura : Form
    {
        public VentanaTemperatura(int temperatura)
        {
            this.Text = "Temperatura Actual";
            this.Size = new Size(400, 150);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            FondoPanel fondo = new FondoPanel("imagenes/fondoparote.png");
            fondo.Dock = DockStyle.Fill;

            BarraHorizontal barra = new BarraHorizontal(temperatura, 50, "Temperatura (°C)");

           
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, ColumnCount = 1, RowCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            barra.Anchor = AnchorStyles.None;

            layout.Controls.Add(barra);
            fondo.Controls.Add(layout);
            this.Controls.Add(fondo);
        }
    }

    public class VentanaHumedad : Form
    {
        public VentanaHumedad(int humedad)
        {
            this.Text = "Humedad Actual";
            this.Size = new Size(400, 150);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

            FondoPanel fondo = new FondoPanel("imagenes/fondoparote.png");
            fondo.Dock = DockStyle.Fill;

            BarraHorizontal barra = new BarraHorizontal(humedad, 100, "Humedad (%)");

           
            TableLayoutPanel layout = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, ColumnCount = 1, RowCount = 1 };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            barra.Anchor = AnchorStyles.None;

            layout.Controls.Add(barra);
            fondo.Controls.Add(layout);
            this.Controls.Add(fondo);
        }
    }
}