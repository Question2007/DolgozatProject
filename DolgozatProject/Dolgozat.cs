namespace DolgozatProject
{
    public class Dolgozat
    {
        public List<int> pontok = new List<int>();

        public Dolgozat()
        {
            this.pontok = new List<int>();
        }

        public List<int> Pontok { get => pontok; set => pontok = value; }


        public void PontFelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException();
            }
           
            pontok.Add(x);
            
        }


        public bool MindenkiMegirta()
        {
            if (pontok.Count == 0)
            {
                throw new InvalidOperationException("Nem írta meg senki/ Nincs egy pont sem.");
            }
            foreach (var pont in pontok)
            {
                if (pont == -1)
                {
                    return false;
                }
            }
            return true;
        }

        public int Bukas()
        {
            if (pontok.Count == 0)
            {
                throw new InvalidOperationException("Nincs megadva egy pont sem");
            }
            int bukott_diakok = 0;
            foreach (var pont in pontok)
            {
                if (pont < 50 && pont > 0)
                {
                    bukott_diakok++;
                }
            }

            return bukott_diakok;
        }


        public int Elegseges()
        {
            int elegsegesek = 0;
            foreach (var pont in pontok)
            {
                if (50 <= pont && pont <= 60)
                {
                    elegsegesek++;
                }
            }

            return elegsegesek;
        }

        public int Kozepes()
        {
            int kozepesek = 0;
            foreach (var pont in pontok)
            {
                if (61 <= pont && pont <= 70)
                {
                    kozepesek++;
                }
            }

            return kozepesek;
        }

        public int Jo()
        {
            int jok = 0;
            foreach (var pont in pontok)
            {
                if (71 <= pont && pont <= 80)
                {
                    jok++;
                }
            }

            return jok;
        }

        public int Jeles()
        {
            int jelesek = 0;
            foreach (var pont in pontok)
            {
                if (pont >= 81)
                {
                    jelesek++;
                }
            }

            return jelesek;
        }

        public bool Gyanus(int kivalok)
        {
            if (kivalok < 0)
            {
                throw new ArgumentException("A kiválók száma nem lehet negatív.");
            }
            int jelesek_szama = Jeles();

            if (kivalok < jelesek_szama)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Ervenytelen()
        {
            int nem_irtak_szama = 0;
            int irok_fele = Convert.ToInt32(pontok.Count / 2);

            foreach (var pont in pontok)
            {
                if (pont == -1)
                {
                    nem_irtak_szama++;
                }
            }

            if (nem_irtak_szama >= irok_fele)
            {
                return true;
            }
            else { 
                return false; 
            }
        }
    }
}
