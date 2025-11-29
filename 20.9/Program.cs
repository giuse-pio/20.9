namespace _20._9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile = Console.ReadLine();
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine("File not found");
                    inputFile = "";
                }
            }
            var file = new StreamReader(inputFile);
            int countP = 0;
            int countN = 0;
            float sommaP = 0;
            float sommaN = 0;
            while (!file.EndOfStream)
            {
                var line = file.ReadLine();
                if(!float.TryParse(line, out float numero))
                {
                    Console.WriteLine($"Invalid number: {line}");
                    continue;
                }
                if(numero > 0)
                {
                    countP++;
                    sommaP+= numero;
                }
                else
                {
                    countN++;
                    sommaN+= numero;
                }
            }
            Console.WriteLine($"i numeri positivi sono {countP} e la loro somma è {sommaP}\n" +
                $"invece i numeri negativi sono {countN} e la loro somma è {sommaN}");
            file.Close();
        }
    }
}
