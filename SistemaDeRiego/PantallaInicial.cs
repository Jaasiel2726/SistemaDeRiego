using SistemaDeRiego;
using System.Drawing;
using System.Windows.Forms;

namespace SistemaDeRiego
{
    
    public class PantallaInicial : Form
    {
        public PantallaInicial()
        {
            this.Text = "Bienvenido";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

          
            TableLayoutPanel layoutCentrado = new TableLayoutPanel();
            layoutCentrado.Dock = DockStyle.Fill;
            layoutCentrado.ColumnCount = 1;
            layoutCentrado.RowCount = 1;
            layoutCentrado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutCentrado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutCentrado.BackColor = Color.Transparent; 

            FondoPanel fondo = new FondoPanel("imagenes/fondo_bienvenido.png");
            fondo.Dock = DockStyle.Fill;

            Button btnIniciar = new Button();
            btnIniciar.Text = "Iniciar";
            btnIniciar.Font = new Font("Arial", 20, FontStyle.Bold);
            btnIniciar.AutoSize = true;
            btnIniciar.Anchor = AnchorStyles.None; 

           
            btnIniciar.Click += (sender, e) => {
                this.Hide(); 
                PantallaPrincipal pp = new PantallaPrincipal();
                pp.FormClosed += (s, args) => this.Close(); 
                pp.Show(); 

                
            };

            layoutCentrado.Controls.Add(btnIniciar, 0, 0);
            fondo.Controls.Add(layoutCentrado);
            this.Controls.Add(fondo);
        }
    }
}