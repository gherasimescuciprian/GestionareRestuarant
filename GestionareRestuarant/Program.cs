using RestaurantModele;

namespace RestaurantApp
{
    class Program
    {
        public static void Main()
        {
            List<Comanda> comenzi = new List<Comanda>();
            Comanda? comandaNoua = null;
            string optiune;

            do
            {
                Console.WriteLine("C. Citire comanda de la tastatura");
                Console.WriteLine("I. Afisare ultima comanda");
                Console.WriteLine("A. Afisare toate comenzile");
                Console.WriteLine("T. Afisare comenzi peste 50 lei");
                Console.WriteLine("S. Salvare comanda");
                Console.WriteLine("X. Inchidere program");

                Console.WriteLine("Alegeti o optiune:");
                optiune = Console.ReadLine()?.ToUpper() ?? string.Empty;

                switch (optiune)
                {
                    case "C":
                        comandaNoua = CitireComandaTastatura();
                        break;

                    case "I":
                        AfisareComanda(comandaNoua);
                        break;

                    case "A":
                        AfisareComenzi(comenzi);
                        break;

                    case "T":
                        AfisareComenziScumpe(comenzi);
                        break;

                    case "S":
                        if (comandaNoua != null)
                        {
                            comenzi.Add(comandaNoua);
                            Console.WriteLine("Comanda salvata.");
                        }
                        else
                        {
                            Console.WriteLine("Nu exista comanda.");
                        }
                        break;

                    case "X":
                        Console.WriteLine("Aplicatia se inchide...");
                        return;

                    default:
                        Console.WriteLine("Optiune invalida!");
                        break;
                }

            } while (optiune != "X");
        }

        // 🔹 Citire comanda
        public static Comanda CitireComandaTastatura()
        {
            Console.WriteLine("Nume client:");
            string numeClient = Console.ReadLine();

            Client client = new Client(numeClient);

            Console.WriteLine("Numar masa:");
            int.TryParse(Console.ReadLine(), out int nrMasa);

            Masa masa = new Masa(nrMasa);

            Comanda comanda = new Comanda(client, masa);

            Console.WriteLine("Numar produse:");
            int.TryParse(Console.ReadLine(), out int nrProduse);

            for (int i = 0; i < nrProduse; i++)
            {
                Console.Write($"Produs {i + 1} nume: ");
                string nume = Console.ReadLine();

                Console.Write("Pret: ");
                double.TryParse(Console.ReadLine(), out double pret);

                Produs produs = new Produs(nume, pret);
                comanda.AdaugaProdus(produs);
            }

            return comanda;
        }

        // 🔹 Afisare o comanda
        public static void AfisareComanda(Comanda comanda)
        {
            if (comanda != null)
                Console.WriteLine(comanda.Info());
            else
                Console.WriteLine("Nu exista comanda.");
        }

        // 🔹 Afisare toate comenzile
        public static void AfisareComenzi(List<Comanda> comenzi)
        {
            Console.WriteLine("Comenzile sunt:");

            foreach (var c in comenzi)
            {
                AfisareComanda(c);
            }
        }

        // 🔹 Filtrare comenzi scumpe
        public static void AfisareComenziScumpe(List<Comanda> comenzi)
        {
            Console.WriteLine("Comenzi peste 50 lei:");

            var filtrate = comenzi.Where(c => c.CalculeazaTotal() > 50);

            foreach (var c in filtrate)
            {
                AfisareComanda(c);
            }
        }
    }
}