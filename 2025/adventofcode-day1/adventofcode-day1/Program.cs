using System.Diagnostics;

namespace adventofcode_day1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TestZeroCrossings();

            int dial = 50; // starting point
            int line_count = 0;
            int zeros = 0;

            bool part1 = false;
            bool part2 = true;

            string[] lines = File.ReadAllLines("adventofcode-day1-input.txt");

            foreach (string line in lines)
            {
                line_count++;

                // check for bad line
                if (line.Length < 2)
                {
                    Console.WriteLine(line_count + ": Invalid input (" + line + ")");
                    continue;
                }

                // validate direction
                int multiplier;
                if (line[0] == 'L')
                    multiplier = -1;
                else if (line[0] == 'R')
                    multiplier = 1;
                else
                {
                    throw new Exception(line_count + ": Invalid direction (" + line + ")");
                }

                // validate number of clicks
                if (!int.TryParse(line.Substring(1), out int clicks))
                {
                    throw new Exception(line_count + ": Error parsing clicks (" + line + ")");
                }

                if (part1)
                {
                    // update dial
                    dial = Modulo(dial + (clicks * multiplier), 100);

                    if (dial == 0) zeros++;
                }
                else if (part2)
                {
                    zeros += GetNumberOfZeroCrossings(dial, clicks * multiplier);

                    // update dial
                    dial = Modulo(dial + (clicks * multiplier), 100);
                }
            }

            Console.WriteLine("Zeros: " + zeros);
        }

        static int Modulo(int number, int divisor)
        {
            return (number % divisor + divisor) % divisor;
        }

        static void TestZeroCrossings()
        {
            Debug.Assert(GetNumberOfZeroCrossings(1, 3) == 0);      // 1
            Debug.Assert(GetNumberOfZeroCrossings(50, -10) == 0);   // 2
            Debug.Assert(GetNumberOfZeroCrossings(50, 100) == 1);   // 3
            Debug.Assert(GetNumberOfZeroCrossings(50, -100) == 1);  // 4
            Debug.Assert(GetNumberOfZeroCrossings(50, 200) == 2);   // 5
            Debug.Assert(GetNumberOfZeroCrossings(50, -200) == 2);  // 6
            Debug.Assert(GetNumberOfZeroCrossings(50, 50) == 1);    // 7a
            Debug.Assert(GetNumberOfZeroCrossings(50, 150) == 2);   // 7b
            Debug.Assert(GetNumberOfZeroCrossings(50, 250) == 3);   // 7c
            Debug.Assert(GetNumberOfZeroCrossings(50, -50) == 1);   // 8a
            Debug.Assert(GetNumberOfZeroCrossings(50, -150) == 2);  // 8b
            Debug.Assert(GetNumberOfZeroCrossings(50, -250) == 3);  // 8c
            Debug.Assert(GetNumberOfZeroCrossings(0, 123) == 1);    // 9a
            Debug.Assert(GetNumberOfZeroCrossings(0, 258) == 2);    // 9b
            Debug.Assert(GetNumberOfZeroCrossings(0, 200) == 2);    // 9c
            Debug.Assert(GetNumberOfZeroCrossings(0, -123) == 1);   // 10a
            Debug.Assert(GetNumberOfZeroCrossings(0, -258) == 2);   // 10b
            Debug.Assert(GetNumberOfZeroCrossings(0, -200) == 2);   // 10c
        }

        static int GetNumberOfZeroCrossings(int dial, int clicks)
        {
            // there are a number of scenarios that need to be handled 
            // including some subtle edge cases
            // 1. Rotate right that doesn't hit or cross 0.
            // 2. Rotate left that doesn't hit of cross 0.
            // 3. Rotate right that crosses 0.
            // 4. Rotate left that crosses 0.
            // 5. Rotate right that crosses 0 more than once.
            // 6. Rotate left that crosses 0 more than once.
            // 7. Rotate right that lands on 0 (must be tested in combination with 3, and 5)
            // 8. Rotate left that lands on 0 (must be tested in combination against 4, and 6)
            // 9. Rotate right that starts on 0 (must be tested in combination with 3, 5, and 7)
            // 10.Rotate left that starts on 0 (must be tested in combination with 4, 6, and 8)

            int zeros = 0;

            if (clicks > 0) // rotate right
            {
                if (dial + clicks < 100) return 0; // handles #1

                zeros = clicks / 100; // handles #5

                if (dial + (clicks % 100) >= 100) zeros += 1; // handles #3 & #7
            }
            else // if (clicks < 0)
            {
                if (dial + clicks > 0) return 0; // handles #2

                zeros = Math.Abs(clicks) / 100; // handles #6

                if (dial == 0) dial = 100;
                if (dial + (clicks % 100) <= 0) zeros += 1; // handles #4 & #8
            }

            return zeros;
        }
    }
}
