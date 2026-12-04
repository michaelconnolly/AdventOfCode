using System;
using System.Collections.Generic;
using System.Diagnostics;


namespace AdventOfCode2026 {


    internal class WaypointManager {

        string instructions;
        string instructions2;
        long currentLocation = 0;
        long currentLocation2 = 0;


        private enum waypointColors {
            r = 0,
            o = 1,
            y = 2,
            g = 3,
            b = 4,
            v = 5
        }

        public WaypointManager(string lines) {

            this.instructions = lines;
            Console.WriteLine("instructions: " + this.instructions);
            this.ProcessInstructions(this.instructions);

            this.instructions2 = CreateNewInstructions(this.instructions);
            Console.WriteLine("instructions: " + this.instructions2);
        }

        public string CreateNewInstructions(string instructions) {

            string output = "";
            Dictionary<char, int> colorCounts = new Dictionary<char, int>();

            foreach (char instruction in instructions) {
                if (colorCounts.ContainsKey(instruction)) {
                    colorCounts[instruction] += 1;
                }
                else {
                    colorCounts[instruction] = 1;
                }
            }

            bool fContinue = true;
            while (fContinue) {

                int currentPreferredDistance = 6;
                bool fFoundNextColor = false;

                while (!fFoundNextColor) {

                    waypointColors currentColor = this.WhatColorIsThisWaypoint(this.currentLocation2);
                    waypointColors nextPreferredColor = this.WhatColorIsThatDistance(currentColor, currentPreferredDistance);
                    char nextPreferredChar = (char)nextPreferredColor.ToString()[0];

                    if (colorCounts.ContainsKey(nextPreferredChar)) {

                        for (int i = 0; i < colorCounts[nextPreferredChar]; i++) {

                            // Add the char to the output string.
                            output += nextPreferredChar;

                            // Figure out how far the move us.  Since this is a loop, the first time around
                            // is current prefered distance, everything else is jumping to same color, which is 6.
                            if (i == 0) {
                                currentLocation2 += currentPreferredDistance;
                            }
                            else {
                                currentLocation2 += 6;
                            }
                        }

                        fFoundNextColor = true;
                        colorCounts.Remove(nextPreferredChar);

                    }
                    else {
                        currentPreferredDistance -= 1;
                    }
                }

                if (colorCounts.Keys.Count == 0) {
                    fContinue = false;
                }
            }

            return output;
        }


        private waypointColors WhatColorIsThatDistance(waypointColors colorStart, int distance) {

            Debug.Assert(distance > 0);
            Debug.Assert(distance <= 6);

              int startIndex = (int) colorStart;
            int endIndex = (startIndex + distance) % 6;
            waypointColors colorEnd = (waypointColors)endIndex;

            return colorEnd;
        }


        private waypointColors WhatColorIsThisWaypoint(long index) {

            long colorIndex = index % 6;
            return (waypointColors)colorIndex;  
        }

      

        private void MoveToNextWaypoint(waypointColors nextWaypoint) {
            // figure out where the next waypoint is.
            // move state information to there.

            waypointColors currentLocation = this.WhatColorIsThisWaypoint(this.currentLocation);
            
            int distance = this.DistanceBetweenWaypoints(currentLocation, nextWaypoint);
            this.currentLocation += distance;
  
            return;
        }

       private waypointColors ConvertColorChar(char colorChar) {
            switch (colorChar) {
                case 'r':
                    return waypointColors.r;
                case 'o':
                    return waypointColors.o;
                case 'y':
                    return waypointColors.y;
                case 'g':
                    return waypointColors.g;
                case 'b':
                    return waypointColors.b;
                case 'v':
                    return waypointColors.v;
                default:
                    Debug.Assert(false, "Invalid color character: " + colorChar);
                    return waypointColors.r;
            }
        }




        private int DistanceBetweenWaypoints(waypointColors color1, waypointColors color2) {
            // figure out where the next waypoint is.
            // move state information to there.

            int color1Index = (int)color1;
            int color2Index = (int)color2;

            if (color2Index > color1Index) {
                return color2Index - color1Index;
            }
            else if ( color2Index == color1Index) {
                return 6;
            }
            else {
                return (6 - color1Index) + color2Index;
            }
        }

        private void ProcessInstructions(string instructions) {

            this.currentLocation = 0;

            foreach (char instruction in instructions) {

                waypointColors nextWaypoint = this.ConvertColorChar(instruction);
                this.MoveToNextWaypoint(nextWaypoint);
            }
        }

        public long QuestionOne() {

            return this.currentLocation;
        }


        public long QuestionTwo() {

            return this.currentLocation2;
        }
    }
}
