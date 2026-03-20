using System.Text;

namespace RestaurantModele
{
    public class Produs
    {
        public string Nume { get; set; }
        public double Pret { get; set; }

        public Produs()
        {
            Nume = string.Empty;
            Pret = 0;
        }

        public Produs(string nume, double pret)
        {
            Nume = nume;
            Pret = pret;
        }

        public string Info()
        {
            return $"Produs: {Nume}, Pret: {Pret} lei";
        }
    }

    public class Client
    {
        public string Nume { get; set; }

        public Client()
        {
            Nume = string.Empty;
        }

        public Client(string nume)
        {
            Nume = nume;
        }
    }

    public class Masa
    {
        public int Numar { get; set; }
        public bool EsteOcupata { get; set; }

        public Masa()
        {
            Numar = 0;
            EsteOcupata = false;
        }

        public Masa(int numar)
        {
            Numar = numar;
            EsteOcupata = false;
        }
    }

    public class Comanda
    {
        private List<Produs> produse;

        public Client Client { get; set; }
        public Masa Masa { get; set; }

        public Comanda()
        {
            produse = new List<Produs>();
        }

        public Comanda(Client client, Masa masa)
        {
            Client = client;
            Masa = masa;
            produse = new List<Produs>();
        }

        public void AdaugaProdus(Produs produs)
        {
            produse.Add(produs);
        }

        public double CalculeazaTotal()
        {
            double total = 0;
            foreach (var p in produse)
            {
                total += p.Pret;
            }
            return total;
        }

        public string Info()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine($"Client: {Client.Nume}");
            sb.AppendLine($"Masa: {Masa.Numar}");
            sb.AppendLine("Produse:");

            foreach (var p in produse)
            {
                sb.AppendLine(p.Info());
            }

            sb.AppendLine($"Total: {CalculeazaTotal()} lei");

            return sb.ToString();
        }
    }

    public class Chelner
    {
        public string Nume { get; set; }

        public Chelner()
        {
            Nume = string.Empty;
        }

        public Chelner(string nume)
        {
            Nume = nume;
        }

        public void PreiaComanda(Comanda comanda)
        {
            Console.WriteLine($"Chelnerul {Nume} a preluat comanda.");
        }
    }

}