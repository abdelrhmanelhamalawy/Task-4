namespace SEARCH
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = Convert.ToInt32(Console.ReadLine());

            List<int> numbers = new List<int>();

            for (int i = 0; i < x; i++)
            {

                int num = Convert.ToInt32(Console.ReadLine());
                try
                {
                    if (numbers.Contains(num))
                    {
                        throw new Exception("there is Duplicate number: " + num + " don't duplicate again");
                    }
                    else
                    {

                        numbers.Add(num);
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            for (int j = 0; j < numbers.Count; j++)
            {
                Console.WriteLine(numbers[j]);
            }
            words("h");
        }
        static void words (string input) 
        {
            bool val = false ;
            for (int i = 0; i < input.Length; i++)
            {
              
                if (!(input[i] == 'a' || input[i] == 'e' || input[i] == 'i' || input[i] == 'o' || input[i] == 'u'))
                {
                   val  = false ;
                }
                
            }
            try
                {
                    if (val)
                    { throw new Exception("string contains non vowel characters"); }
                    
                }
                catch(Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    
                }

        }
    }
}
