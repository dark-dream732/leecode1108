namespace LeetCode_1108
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("輸入網址，系統使其無效化");
            string str = Console.ReadLine();
            Console.WriteLine(DefangIPaddr(str));
        }

        static string DefangIPaddr(string address)
        {
            string result = "";

            foreach (char item in address)
            {

                if (item == '.')
                {
                    result += "[.]";
                }
                else
                {

                    result += item;
                }
            }
            return result;
        }
    }
}