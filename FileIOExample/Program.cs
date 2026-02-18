namespace FileIOExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //WriteToFile();
            //AppendToFile();
            //ReadFile();
            //ReadEntireFile("..\\..\\..\\email.txt");
            FileToArray("..\\..\\..\\email.txt");
            //pause
            Console.Read();
        }

        static void WriteToFile()
        {
            using (StreamWriter testFile = File.CreateText("..\\..\\..\\email.txt"))
            {
                testFile.WriteLine($"Ive been having some weird thoughts recently. Like is any of this for real?");
            }
        }

        static void AppendToFile()
        {
            using (StreamWriter testFile = File.AppendText("..\\..\\..\\email.txt"))
            {
                testFile.WriteLine("Follow your heart Sora...");
            }
        }

        static void ReadFile()
        {
            using (StreamReader testFile = new StreamReader("..\\..\\..\\email.txt"))
            {
                Console.WriteLine(testFile.ReadLine());
                Console.WriteLine(testFile.ReadLine());
            }
        }

        static void ReadEntireFile(string filePath)
        {
            using (StreamReader testFile = new StreamReader(filePath))
            {
                do
                {
                    Console.WriteLine(testFile.ReadLine());

                } while (!testFile.EndOfStream);
                



            }
        }

        static int CountOfLinesIn(string filePath)
        {
            int count = 0; 
            using (StreamReader testFile = new StreamReader (filePath))
            {
                
                do
                {
                    testFile.ReadLine();
                    count++;
                }while (!testFile.EndOfStream);
            }
            return count;
        }

        static string[,] FileToArray(string filePath)
        {
            string[,] customerData = new string[5, CountOfLinesIn(filePath)];
            string[] temp;
            int counter = 0;
            

            using (StreamReader testFile = new StreamReader (filePath))
            {
                
                do
                {
                    
                    temp = testFile.ReadLine().Split(",");

                    if (temp.Length == 5)
                    {
                        temp[0] = temp[0].Replace("\"$$", "");
                        temp[3] = temp[3].Replace("\"", "");

                        customerData[0, counter] = temp[0];
                        customerData[1, counter] = temp[1];
                        customerData[2, counter] = temp[2];
                        customerData[3, counter] = temp[3];
                        Console.WriteLine(temp[0]);
                    }

                    counter++;
                    
                }while(!testFile.EndOfStream);
            }

            return customerData;
        }
    }
}
