// ------------------------------
// Uebung_4_4_Strings_Palidrom
// ------------------------------

namespace Uebung_4_4_Strings_Palidrom;

class Program
{
    static void Main(string[] args)
    {
        Palidrom("Reittier");
    }
    static void Palidrom(string s)
    {
        s = s.Replace(" ","");
        s = s.ToLower();

        Console.Write($"{s}\n");

        for (int i = s.Length - 1; i >= 0; i--)
        {
            Console.Write(s[i]);
        }
        /*
        for(int i = 0; i <= s.Length; i++)
        {
            if(s[i] == s[s.Length-i])
            {
                Console.Write("Es handelt sich um ein Palidrom");
            }
        }
        */
    }
}
