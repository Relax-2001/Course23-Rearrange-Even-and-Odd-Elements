using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course23_Rearrange_Even_and_Odd_Elements
{
    internal class Program
    {
        public static void RerangeEvenOdd(Queue<int> Numbers)
        {
            Queue<int> Even = new Queue<int>();
            Queue<int> Odd = new Queue<int>();


            while(Numbers.Count > 0)
            {
                if (Numbers.Peek() % 2 == 0)
                {
                    Even.Enqueue(Numbers.Dequeue());
                }
                else
                {
                    Odd.Enqueue(Numbers.Dequeue());
                }
            }

            while(Even.Count > 0)
            {
                Numbers.Enqueue(Even.Dequeue());
            }

            while(Odd.Count > 0)
            {
                Numbers.Enqueue((Odd.Dequeue()));
            }

          
        }
        static void Main(string[] args)
        {

            Queue<int> Numbers = new Queue<int>(new[] { 1, 2, 3, 4, 5, 6 });

            RerangeEvenOdd(Numbers);

            Console.WriteLine(string.Join("," , Numbers));// Output: 2, 4, 1, 3, 5 , 6
        }
    }
}
