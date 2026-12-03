using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Student Score Processing");
            
            /*
            //การเข้าถึงและแก้ไขสมาชิกในอาร์เรย์
            int[] scores = { 75, 82, 68, 90, 79 };
            Console.WriteLine(scores[0]);
            Console.WriteLine(scores[2]);
            scores[2] = 85;
            Console.WriteLine(scores[2]);
            Console.WriteLine(scores.Length);
            */

            /*
            //การวนซ้ำอาร์เรย์ด้วย for
            int[] scoresFor = { 75, 82, 68, 90, 79 };
            for (int i = 0; i < scoresFor.Length; i++)
            {
                Console.WriteLine($"Index {i}: {scoresFor[i]}");
            }
            */

            /*
            //การวนซ้ำอาร์เรย์ด้วย foreach
            int[] scoresForeach = { 75, 82, 68, 90, 79 };
            foreach (int score in scoresForeach)
            {
                Console.WriteLine(score);
            }
            */

            /*
            //ข้อผิดพลาดจากดัชนีเกินขอบเขต IndexOutOfRangeException
            int[] scoresOutOfRange = { 75, 82, 68, 90, 79 };
            // Console.WriteLine(scoresOutOfRange[5]);
            int index = 5;
            if (index >= 0 &&
                index < scoresOutOfRange.Length)
            {
                Console.WriteLine(scoresOutOfRange[index]);
            }
            */

            /*
            //การหาผลรวมและค่าเฉลี่ย
            int[] scoresSumAvg = { 75, 82, 68, 90, 79 };
            int sum = 0;
            foreach (int score in scoresSumAvg)
            {
                sum += score;
            }
            double average = (double)sum / scoresSumAvg.Length;
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average:F2}");
            */

            /*
            //การหาค่าสูงสุดและค่าต่ำสุด
            int[] scoresMaxMin = { 75, 82, 68, 90, 79 };
            int maxScore = scoresMaxMin[0];
            int minScore = scoresMaxMin[0];
            foreach (int score in scoresMaxMin)
            {
                if (score > maxScore) { maxScore = score; }
                if (score < minScore) { minScore = score; }
            }
            Console.WriteLine($"Max: {maxScore}");
            Console.WriteLine($"Min: {minScore}");
            */

            /*
            //การค้นหาข้อมูลแบบลำดับ Linear Search
            int[] scoresSearch = { 75, 82, 68, 90, 79 };
            int target = 90;
            int foundIndex = -1;
            for (int i = 0; i < scoresSearch.Length; i++)
            {
                if (scoresSearch[i] == target)
                {
                    foundIndex = i;
                    break;
                }
            }
            if (foundIndex != -1)
            {
                Console.WriteLine($"Found at index {foundIndex}");
            }
            else
            {
                Console.WriteLine("Not found");
            }
            */

            /*
            //การเรียงลำดับข้อมูลในอาร์เรย์ Array Sorting
            int[] scoresSort = { 75, 82, 68, 90, 79 };
            Array.Sort(scoresSort);
            foreach (int score in scoresSort)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            */

            /*
            //การอ้างอิงและคัดลอกอาร์เรย์
            int[] scoresRef = { 75, 82, 68 };
            int[] referenceScores = scoresRef;
            int[] copiedScores = (int[])scoresRef.Clone();
            referenceScores[0] = 90;
            copiedScores[0] = 100;
            Console.WriteLine(scoresRef[0]);
            Console.WriteLine(referenceScores[0]);
            Console.WriteLine(copiedScores[0]);
            */

            /*
            //การเข้าถึงสมาชิกของอาร์เรย์สองมิติ
            int[,] scores2D =
            {
                { 80, 75, 90 },
                { 70, 85, 88 }
            };
            Console.WriteLine(scores2D[0, 1]);
            Console.WriteLine(scores2D[1, 2]);
            */

            /*
            //การตรวจสอบขนาดของอาร์เรย์หลายมิติ
            int[,] scoresSize2D = new int[2, 3];
            Console.WriteLine(scoresSize2D.Rank);
            Console.WriteLine(scoresSize2D.Length);
            Console.WriteLine(scoresSize2D.GetLength(0));
            Console.WriteLine(scoresSize2D.GetLength(1));
            */

            /*
            //การวนซ้ำอาร์เรย์สองมิติ
            int[,] scoresLoop2D =
            {
                { 80, 75, 90 },
                { 70, 85, 88 }
            };
            for (int row = 0; row < scoresLoop2D.GetLength(0); row++)
            {
                for (int col = 0; col < scoresLoop2D.GetLength(1); col++)
                {
                    Console.Write($"{scoresLoop2D[row, col]} ");
                }
                Console.WriteLine();
            }
            */

            /*
            //แนวคิดและโครงสร้าง อาร์เรย์ซ้อน Jagged Array
            int[][] scores = new int[3][];
            scores[0] = new int[] { 80, 75, 90 };
            scores[1] = new int[] { 70, 85 };
            scores[2] = new int[] { 88, 92, 78, 84 };
            */

            /*
            //การเข้าถึงและวนซ้ำ อาร์เรย์ซ้อน
            int[][] scores =
            {
                new int[] { 80, 75, 90 },
                new int[] { 70, 85 },
                new int[] { 88, 92, 78, 84 }
            };
            for (int row = 0; row < scores.Length; row++)
            {
                for (int col = 0; col < scores[row].Length; col++)
                {
                    Console.Write($"{scores[row][col]} ");
                }
                Console.WriteLine();
            }
            */

            /*
            //แนวคิด Collection และ Generic List<T>
            // ต้องใช้ using System.Collections.Generic;
            List<int> scores = new List<int>();
            Console.WriteLine(scores.Count);
            scores.Add(75);
            scores.Add(82);
            Console.WriteLine(scores.Count);
            */

            /*
            //การเพิ่มและแทรกสมาชิกใน List
            List<int> scores = new List<int>() { 75, 82 };
            scores.Add(90);
            scores.AddRange(new int[] { 68, 79 });
            scores.Insert(1, 85);
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            */

            /*
            //การเข้าถึงและลบสมาชิกใน List
            List<int> scores = new List<int>() { 75, 82, 68, 90 };
            scores.Remove(68);
            scores.RemoveAt(0);
            Console.WriteLine(scores[0]);
            Console.WriteLine(scores.Count);
            */

            /*
            //การค้นหาและเรียงลำดับข้อมูลใน List
            List<int> scores = new List<int>() { 75, 90, 68, 82 };
            Console.WriteLine(scores.Contains(90));
            Console.WriteLine(scores.IndexOf(90));
            scores.Sort();
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            */

            /*
            //การวนซ้ำข้อมูลใน List
            List<string> names = new List<string>() { "Anan", "Mali", "Somchai" };
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"{i}: {names[i]}");
            }
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
            */

            /*
            //การแปลงระหว่าง Array และ List
            int[] scores = { 75, 82, 68 };
            List<int> scoreList = new List<int>(scores);
            scoreList.Add(90);
            int[] resultConvert = scoreList.ToArray();
            foreach (int score in resultConvert)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            */

            /*
            //โครงสร้างและคุณสมบัติของ String
            string text = "Computer";
            Console.WriteLine(text.Length);
            Console.WriteLine(text[0]);
            Console.WriteLine(text[3]);
            Console.WriteLine(text[text.Length - 1]);
            */

            /*
            //การตรวจสอบและค้นหาข้อความ
            string email = "student@udru.ac.th";
            Console.WriteLine(email.Contains("@"));
            Console.WriteLine(email.StartsWith("student"));
            Console.WriteLine(email.EndsWith(".th"));
            Console.WriteLine(email.IndexOf("@"));
            */

            /*
            //การตัดข้อความด้วย Substring()
            string code = "CS34204";
            string prefix = code.Substring(0, 2);
            string number = code.Substring(2, 5);
            Console.WriteLine(prefix);
            Console.WriteLine(number);
            */

            /*
            //การปรับรูปแบบและแทนที่ข้อความ
            string text = " Advanced Programming ";
            string result = text.Trim();
            result = result.Replace("Advanced", "C#");
            result = result.ToUpper();
            Console.WriteLine($"Original: [{text}]");
            Console.WriteLine($"Result: [{result}]");
            */

            /*
            //การแยกและรวมข้อความ Split and Join
            string data = "Anan, 82, Computer Science";
            string[] parts = data.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
                Console.WriteLine(parts[i]);
            }
            string resultJoin = string.Join(" | ", parts);
            Console.WriteLine(resultJoin);
            */

            /*
            //การเปรียบเทียบข้อความ
            string answer = "YES";
            bool result1 = answer == "yes";
            bool result2 = answer.Equals("yes", StringComparison.OrdinalIgnoreCase);
            Console.WriteLine(result1);
            Console.WriteLine(result2);
            */
        }
    }
}
