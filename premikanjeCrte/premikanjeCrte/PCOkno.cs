using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace premikanjeCrte
{
    public partial class PCOkno: Form
    {
        public PCOkno()
        {
            InitializeComponent();
            this.Load += PCOkno_Load; // ob zagonu okna povežemo dogodek Load z metodo PCOkno_Load
        }

        /// <summary>
        /// Metoda, ki se sproži ob nalaganju obrazca in riše črto od leve proti desni.
        /// </summary>
        private async void PCOkno_Load(object sender, EventArgs e) // asinhrona metoda (async zaradi await)
        {
            Graphics platno = this.CreateGraphics(); // ustvarimo grafični objekt za neposredno risanje na okno

            Pen pisalo = new Pen(Color.Black, 2);

            int y = this.ClientSize.Height / 2; // višina okna, kjer bomo risali črto

            for (int x = 0; x < this.ClientSize.Width; x += 5) // črto riše po delih (vsakih 5 pikslov)
            {
                platno.DrawLine(pisalo, x, y, x + 5, y); // nariše črto dolžine 5 pikslov na višini y
                await Task.Delay(20); // počaka 20 ms, preden nadaljuje izvajanje, in ustvari animacijski učinek

                // Task.Delay(20) ustvari opravilo (Task), ki se zaključi po 20 ms
                // await poskrbi, da metoda začasno prekine izvajanje, dokler se Task ne zaključi (vmes ostale operacije tečejo v ozadju)
            }

            //this.Invalidate(); // če ponovno izrišemo okno, narisano izgine
        }
    }
}