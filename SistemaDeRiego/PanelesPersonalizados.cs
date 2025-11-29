using System;
using System.Drawing;
using System.Windows.Forms;


namespace SistemaDeRiego
{
   
    public class FondoPanel : Panel
    {
        private Image imagen;

        public FondoPanel(string rutaImagen)
        {
            
            this.DoubleBuffered = true;
            try
            {
                imagen = Image.FromFile(rutaImagen);
            }
            catch (Exception e)
            {
                Console.WriteLine("No se pudo cargar la imagen de fondo: " + rutaImagen);
                imagen = null;
            }
        }

      
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (imagen != null)
            {
               
                e.Graphics.DrawImage(imagen, 0, 0, this.Width, this.Height);
            }
        }
    }


    public class NivelPanel : Panel
    {
        private int nivel;

        public NivelPanel(int nivel)
        {
            this.nivel = nivel;
            this.DoubleBuffered = true;
            this.Size = new Size(200, 400);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics; 

          
            g.FillRectangle(Brushes.LightGray, 50, 50, 100, 300);

            // g.setColor(Color.BLUE);
            int alturaAgua = (int)(nivel * 3); // 300px / 100%
            g.FillRectangle(Brushes.Blue, 50, 350 - alturaAgua, 100, alturaAgua);

            // g.setColor(Color.BLACK);
            g.DrawRectangle(Pens.Black, 50, 50, 100, 300);

            g.DrawString("Nivel actual: " + nivel + "%",
                new Font("Arial", 10), Brushes.Black, new PointF(60, 30));
        }
    }

  
    public class BarraHorizontal : Panel
    {
        private int valor;
        private int max;
        private string etiqueta;

        public BarraHorizontal(int valor, int max, string etiqueta)
        {
            this.valor = valor;
            this.max = max;
            this.etiqueta = etiqueta;
            this.DoubleBuffered = true;
            this.Size = new Size(350, 100);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            int largoTotal = 300;
            int alto = 30;
            int x = 40;
            int y = 40;

            g.FillRectangle(Brushes.LightGray, x, y, largoTotal, alto);

            int largoValor = (int)((double)valor / max * largoTotal);
            g.FillRectangle(Brushes.Orange, x, y, largoValor, alto);

            g.DrawRectangle(Pens.Black, x, y, largoTotal, alto);

            string texto = $"{etiqueta}: {valor}{(etiqueta.Contains("°C") ? "°C" : "%")}";
            g.DrawString(texto,
                new Font("Arial", 16, FontStyle.Bold), Brushes.White, new PointF(x, y - 25));
        }
    }
}