// ------------------------------
// Uebung_4_3_Strings_Reverse
// ------------------------------

namespace Uebung_4_3_Strings_Reverse;

class Program
{
    static void Main(string[] args)
    {
       Console.WriteLine(Reverse("Mata"));
    }

    static string Reverse(string s)
    {
        string ret="";
        for (int i = 0; i<s.Length; i++)
        {
         ret=s[i]+ret;
        }      
        
        return ret;

    }
}
