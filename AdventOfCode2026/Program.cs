using System;
using System.IO;


namespace AdventOfCode2026 {

    internal class Program {

        static string dataFolderPath = "C:\\dev\\AdventOfCode\\AdventOfCode2026\\data\\";


        static void Main(string[] args) {

            //Day01();
            Day02();

            // Keep the console window open.
            Console.WriteLine("\nPress any key to exit.");
            System.Console.ReadKey();
        }


        static string[] GetInputData(string fileName) {

            string[] lines = File.ReadAllLines(dataFolderPath + fileName);
            Console.WriteLine("Size of input array: " + lines.Length);
            return lines;
        }

        static string GetInputDataAll(string fileName) {

            string line = File.ReadAllText(dataFolderPath + fileName);
            Console.WriteLine("Size of input text: " + line.Length);
            line = line.Trim('\n');
            return line;
        }


        static void Day01() {

            string[] lines = GetInputData("input_01.txt");
            ContainerManager containerManager = new ContainerManager(lines);
          
            Console.WriteLine("Question One: " + containerManager.QuestionOne());
            Console.WriteLine("Question Two: " + containerManager.QuestionTwo());
        }


        static void Day02() {

            string input = GetInputDataAll("input_02.txt");
            WaypointManager waypointManager = new WaypointManager(input);

            Console.WriteLine("Question One: " + waypointManager.QuestionOne());
            Console.WriteLine("Question Two: " + waypointManager.QuestionTwo());
        }
    }
}