using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CaravanHomework
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Caravan caravan1 = new Caravan(1, "Family Plus", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Family Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Adventure", 2, 4, true);

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            bool rangeChanged = caravan1.ChangeGuestsRange(3, 6);
            Console.WriteLine($"ChangeGuestsRange(3, 6) на caravan1 -> {rangeChanged}");
            caravan1.PrintInfo();

            PrintSearchByModel(caravans, "Family");
            PrintSearchByModel(caravans, "Mini");
            PrintSearchByModel(caravans, "Adventure");
            PrintSearchByModel(caravans, "Sport");

            Console.WriteLine("\n=== Всички каравани ===");
            foreach (Caravan caravan in caravans)
            {
                caravan.PrintInfo();
            }

            Console.Write("\nВъведи Id: ");
            string? idRaw = Console.ReadLine();

            if (!int.TryParse(idRaw, out int id))
            {
                Console.WriteLine("Невалиден формат");
                ShowAvailableCaravans(caravans);
                return;
            }

            if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
                ShowAvailableCaravans(caravans);
                return;
            }

            Caravan? found = FindById(caravans, id);
            if (found == null)
            {
                Console.WriteLine("Няма каравана с такова Id");
                ShowAvailableCaravans(caravans);
                return;
            }

            Console.Write("Въведи брой гости: ");
            string? guestsRaw = Console.ReadLine();

            if (!int.TryParse(guestsRaw, out int guests))
            {
                Console.WriteLine("Невалиден формат");
                ShowAvailableCaravans(caravans);
                return;
            }

            if (guests <= 0)
            {
                Console.WriteLine("Броят гости трябва да е положително число");
                ShowAvailableCaravans(caravans);
                return;
            }

            bool suitable = found.CanAccommodate(guests);
            Console.WriteLine($"Подходяща за {guests} гости: {suitable}");

            if (suitable)
            {
                bool reserved = found.Reserve();
                Console.WriteLine(reserved
                    ? "Резервацията е успешна."
                    : "Караваната вече е резервирана.");
            }

            ShowAvailableCaravans(caravans);
        }

        static Caravan? FindById(List<Caravan> caravans, int id)
        {
            foreach (Caravan caravan in caravans)
            {
                if (caravan.Id == id)
                {
                    return caravan;
                }
            }

            return null;
        }

        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            List<Caravan> available = new List<Caravan>();

            foreach (Caravan caravan in caravans)
            {
                if (caravan.IsAvailable)
                {
                    available.Add(caravan);
                }
            }

            return available;
        }

        static List<Caravan> SearchByModel(List<Caravan> caravans, string searchedText)
        {
            List<Caravan> matches = new List<Caravan>();

            if (string.IsNullOrWhiteSpace(searchedText))
            {
                return matches;
            }

            string lowerQuery = searchedText.ToLower();

            foreach (Caravan caravan in caravans)
            {
                if (caravan.Model.ToLower().Contains(lowerQuery))
                {
                    matches.Add(caravan);
                }
            }

            return matches;
        }

        static void PrintSearchByModel(List<Caravan> caravans, string query)
        {
            Console.WriteLine($"\nТърсене по модел: \"{query}\"");
            List<Caravan> matches = SearchByModel(caravans, query);

            if (matches.Count == 0)
            {
                Console.WriteLine("Няма намерени каравани");
                return;
            }

            foreach (Caravan match in matches)
            {
                match.PrintInfo();
            }
        }

        static void ShowAvailableCaravans(List<Caravan> caravans)
        {
            Console.WriteLine("\n=== Свободни каравани ===");
            List<Caravan> available = GetAvailableCaravans(caravans);

            if (available.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани");
                return;
            }

            foreach (Caravan caravan in available)
            {
                caravan.PrintInfo();
            }
        }
    }
}
