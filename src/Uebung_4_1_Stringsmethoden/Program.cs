// ------------------------------
// Uebung_4_1_Stringsmethoden
// ------------------------------

namespace Uebung_4_1_Stringsmethoden;

class Program
{
    static void Main(string[] args)
    {
        /*
        string s = "Hallo";
        s = "3AHITS";
        s = s + " Rocks";
        // s wird durch das neue Objekt "3AHITS Rocks" ersetzt
        Console.WriteLine(s);

        string s = "Hallo Welt!";
        */
// Length
//Console.WriteLine(s.Length);

// Indexzugriff
//Console.WriteLine(s[0]);

// CompareTo
//Console.WriteLine(s.CompareTo("Hallo Welt!")); 

// Substring
//Console.WriteLine(s.Substring(0, 5));

// Contains
//Console.WriteLine(s.Contains("Welt"));

// IndexOf, LastIndexOf
//Console.WriteLine(s.IndexOf("l"));
//Console.WriteLine(s.LastIndexOf("l"));

// StartsWith, EndsWith
//Console.WriteLine(s.StartsWith("Hallo"));
//Console.WriteLine(s.EndsWith("!"));

// ToLower, ToUpper
//Console.WriteLine(s.ToLower());
//Console.WriteLine(s.ToUpper());

// Insert
//Console.WriteLine(s.Insert(5, " schöne"));

// PadLeft, PadRight
//Console.WriteLine(s.PadLeft(15, '*'));
//Console.WriteLine(s.PadRight(15, '*'));

// Trim, TrimStart, TrimEnd
string text = "   Hallo Welt!   ";
Console.WriteLine(text.Trim());
Console.WriteLine(text.TrimStart());
Console.WriteLine(text.TrimEnd());
    }
}
