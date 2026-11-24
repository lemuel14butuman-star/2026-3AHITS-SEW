// ------------------------------
// Uebung_4_2_Strings_Revers
// ------------------------------

using System.Runtime.InteropServices;

namespace Uebung_4_2_Strings_Revers;

class Program
{
    static void Main(string[] args)
    {
        Reverse("Leumel");
    }

    static void Reverse(string s)
    {
        for (int i = s.Length - 1; i >= 0; i--)
        {
            Console.Write(s[i]);
        }
    }
}