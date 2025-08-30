using System;
using System.Drawing;
using System.Windows.Forms;

namespace premikanjeLika
{
    public partial class PLOkno: Form
    {
        private Timer timer = new Timer();
        private Random random = new Random();

        private int x = 50; // začetni položaj kroga po osi X
        private int y = 50; 

        private int dx = 5; // hitrost gibanja v smeri osi X
        private int dy = 5; 
        
        private int velikost = 50; // premer kroga
        private Color barva = Color.Black; // začetna barva kroga
        
        private bool jeKrog = true; // če je true, rišemo krog, sicer rišemo kvadrat


        /// <summary>
        /// Konstruktor, ki se izvede ob zagonu okna.
        /// </summary>
        public PLOkno()
        {
            InitializeComponent();

            this.DoubleBuffered = true; // dvojno medpomnjenje, ki zmanjšuje utripanje med risanjem na zaslon
            // najprej riše vsebino na začasni medpomnilnik v pomnilniku

            this.Width = 600; // dimenzije okna
            this.Height = 400;

            timer.Interval = 30;
            timer.Tick += Timer_Tick; // poveže timer z metodo Timer_Tick
            timer.Start();

            this.Paint += PLOkno_Paint; // poveže dogodek Paint z metodo PKOkno_Paint
        }


        /// <summary>
        /// Metoda, ki se pokliče vsakih 30 ms.
        /// </summary>
        private void Timer_Tick(object sender, EventArgs e)
        {
            x += dx; // premik po osi X
            y += dy;

            // odbijanje od leve
            if (x < 0)
            {
                x = 0; // postavi nazaj v okvir
                dx = -dx; // obrne smer gibanja po osi X
                dy = NakljucnaHitrost(); // naključno spremeni hitrost v smeri osi Y
                barva = NakljucnaBarva(); // naključno spremeni barvo
                jeKrog = !jeKrog; // zamenja obliko
            }

            // odbijanje od desne
            if (x + velikost > this.ClientSize.Width)
            {
                x = this.ClientSize.Width - velikost;
                dx = -dx;
                dy = NakljucnaHitrost();
                barva = NakljucnaBarva();
                jeKrog = !jeKrog;
            }

            // odbijanje od zgornje
            if (y < 0) // y = 0 je zgornji rob
            {
                y = 0;
                dy = -dy;
                dx = NakljucnaHitrost();
                barva = NakljucnaBarva();
                jeKrog = !jeKrog;
            }

            // odbijanje od spodnje
            if (y + velikost > this.ClientSize.Height)
            {
                y = this.ClientSize.Height - velikost;
                dy = -dy;
                dx = NakljucnaHitrost();
                barva = NakljucnaBarva();
                jeKrog = !jeKrog;
            }

            this.Invalidate(); // ponovni izris okna (sproži Paint)
        }


        /// <summary>
        /// Metoda, ki vrne naključno vrednost za dx ali dy.
        /// </summary>
        private int NakljucnaHitrost()
        {
            int hitrost;
            do
            {
                hitrost = random.Next(-10, 11); // hitrost; naključno število med -10 in 10
            } 
            while (hitrost == 0); // ponavlja, dokler ni različno od 0 (da se ne ustavi)
            return hitrost;
        }


        /// <summary>
        /// Metoda, ki ustvari naključno barvo.
        /// </summary>
        private Color NakljucnaBarva()
        {
            return Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)); // ustvari barvo iz treh naključnih komponent RGB
        }


        /// <summary>
        /// Metoda za risanje.
        /// </summary>
        private void PLOkno_Paint(object sender, PaintEventArgs e)
        {
            using (Brush copic = new SolidBrush(barva)) // ustvari čopič z določeno barvo
            {
                if (jeKrog)
                    e.Graphics.FillEllipse(copic, x, y, velikost, velikost); // nariše krog
                else
                    e.Graphics.FillRectangle(copic, x, y, velikost, velikost); // nariše kvadrat
            }
        }
    }
}
