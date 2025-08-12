namespace Assignment6._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] product = ProductArray(new int[] {1,2,3,4});
            Console.WriteLine("Product Array: ");
            foreach (int item in product)
            {
                Console.Write(item + " ");
            }
        }
        static int[] ProductArray(int[] arr)
        {
            int[] productArray = new int[arr.Length];
            int n = 0;
        input:
            int product = 1;
            for (int i = 0; i < arr.Length; i++)
            {
                if (i == n)
                {
                    continue;
                }
                    product *= arr[i];
            }
            productArray[n] = product;
            n++;
            if (n < arr.Length)
            {
                goto input;
            }
            return productArray;
        }
    }
}
