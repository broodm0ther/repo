using System;

namespace GitIntegrationLab.Modules
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            int result = a + b;
            Console.WriteLine($"Adding {a} + {b} = {result}");
            return result;
        }
    }
}
