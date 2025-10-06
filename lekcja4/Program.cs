using System.IO;

namespace lekcja4;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Podaj nr operacji którą chcesz wykonać:");
        Console.WriteLine("1.Utwórz.");
        Console.WriteLine("2.Dodaj treść do istniejęcej notatki.");
        Console.WriteLine("3.Wyświetl zawartość notatki.");
        Console.WriteLine("4.Kopiuj notatkę.");
        Console.WriteLine("5.Zamień.");
        Console.WriteLine("6.Usuń");
        int wybor = int.Parse(Console.ReadLine());

        switch (wybor)
        {

            case 1:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();
                
                Console.WriteLine("Podaj treść notki:");
                string content = Console.ReadLine();
                File.WriteAllText($"{path}.txt", content);
                break;
            }
            case 2:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();
                
                Console.WriteLine("Podaj treść notki:");
                string content = Console.ReadLine();
                using (StreamWriter sw = File.AppendText($"{path}.txt"))
                {
                    sw.Write(content);
                }
                break;
            }
            case 3:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();

                if (File.Exists($"{path}.txt"))
                {
                    Console.WriteLine(File.ReadAllText($"{path}.txt"));
                }
                break;
            }
            case 4:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();
                Console.WriteLine("Podaj ścieżke do drugiego pliku:");
                string path2 = Console.ReadLine();
                
                string content = File.ReadAllText($"{path}.txt");
                
                using (StreamWriter sw = File.AppendText($"{path2}.txt"))
                {
                    sw.Write(content);
                }
                break;
            }
            case 5:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();
                Console.WriteLine("Podaj ścieżke do drugiego pliku:");
                string path2 = Console.ReadLine();
                Console.WriteLine("Podaj treść notki:");
                string content = Console.ReadLine();
                
                using (StreamWriter sw = File.AppendText($"{path2}.txt"))
                {
                    sw.Write(content);
                }

                break;
            }
            case 6:
            {
                Console.WriteLine("Podaj ścieżke do pliku:");
                string path = Console.ReadLine();
                File.Delete($"{path}.txt");
                break;
            }
                
        }
    }
}