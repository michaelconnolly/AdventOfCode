using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;


namespace AdventOfCode2026 {

    internal class ContainerManager {

        string[] input;
        Dictionary<int, int> idCounts = new System.Collections.Generic.Dictionary<int,int>();
        Dictionary<int, int> idCountsSortd = new System.Collections.Generic.Dictionary<int, int>();


        public ContainerManager(string[] lines) {

            this.input = lines;

            foreach (string line in this.input) {
                int id = Convert.ToInt32(line);
                if (!(idCounts.ContainsKey(id))) {
                    idCounts[id] = 1;
                }
                else {
                    idCounts[id] += 1;
                }
            }

            foreach (int key in idCounts.Keys) {
                Console.WriteLine("ID: " + key + " Count: " + idCounts[key]);
            }

            idCounts = this.Sort(idCounts);
        }


        private Dictionary<int, int> Sort(Dictionary<int, int> input) {

            Dictionary<int, int> output = new Dictionary<int, int>();


            while (input.Keys.Count > 0) {

                int largestKey = 0;
                foreach (int key in input.Keys) {
                   
                    if ((largestKey == 0) || (input[key] > input[largestKey])) {
                        largestKey = key;
                    }
                }

                output[largestKey] = input[largestKey];
                input.Remove(largestKey);
                //largest = 0;
            }
        

            return output;
        }


        private Dictionary<int, int> SortReverse(Dictionary<int, int> input) {

            Dictionary<int, int> output = new Dictionary<int, int>();

            while (input.Keys.Count > 0) {

                int smallestKey = 0;
                foreach (int key in input.Keys) {

                    if ((smallestKey == 0) || (input[key] < input[smallestKey])) {
                        smallestKey = key;
                    }
                }

                output[smallestKey] = input[smallestKey];
                input.Remove(smallestKey);
            }

            return output;
        }


        public long QuestionOne() {

            Debug.Assert(idCounts.Keys.Count >= 3);

            long returnValue = 1;
            int count = 0;
            foreach (int key in idCounts.Keys) {
                count++;
                returnValue = returnValue * key;

                if (count >= 3) {
                    return returnValue;
                }
            }

            Debug.Assert(false);
            return 0;
        }


        public long QuestionTwo() {

            idCounts = this.SortReverse(idCounts);
            long returnValue = 1;
            int count = 0;

            foreach (int key in idCounts.Keys) {
                count++;
                returnValue = returnValue * key;

                if (count >= 3) {
                    return returnValue;
                }
            }

            Debug.Assert(false);
            return 0;
        }
    }
}