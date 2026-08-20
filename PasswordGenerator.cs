// PasswordGenerator.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

class PasswordGenerator
{
    const int DefaultLength = 16;
    const int DefaultCount = 1;
    const string AmbiguousChars = "0OIl1|";
    static readonly RandomNumberGenerator rng = RandomNumberGenerator.Create();

    static string BuildCharset(bool upper, bool lower, bool digits, bool special, string exclude)
    {
        var sb = new System.Text.StringBuilder();
        if (upper) sb.Append("ABCDEFGHIJKLMNOPQRSTUVWXYZ");
        if (lower) sb.Append("abcdefghijklmnopqrstuvwxyz");
        if (digits) sb.Append("0123456789");
        if (special) sb.Append("!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~");
        if (!string.IsNullOrEmpty(exclude))
        {
            foreach (char c in exclude)
                sb.Replace(c.ToString(), "");
        }
        // Deduplicate
        var set = new HashSet<char>();
        var result = new System.Text.StringBuilder();
        foreach (char c in sb.ToString())
            if (set.Add(c))
                result.Append(c);
        if (result.Length == 0)
            throw new ArgumentException("No characters available for password generation.");
        return result.ToString();
    }

    static string GeneratePassword(string charset, int length)
    {
        var bytes = new byte[length];
        rng.GetBytes(bytes);
        var chars = charset.ToCharArray();
        var pwd = new char[length];
        for (int i = 0; i < length; i++)
            pwd[i] = chars[bytes[i] % chars.Length];
        return new string(pwd);
    }

    static void Main(string[] args)
    {
        var parsed = ParseArgs(args);
        int length = parsed.ContainsKey("length") ? int.Parse(parsed["length"]) :
                     parsed.ContainsKey("l") ? int.Parse(parsed["l"]) : DefaultLength;
        int count = parsed.ContainsKey("count") ? int.Parse(parsed["count"]) :
                    parsed.ContainsKey("n") ? int.Parse(parsed["n"]) : DefaultCount;
        bool upper = parsed.ContainsKey("upper") || parsed.ContainsKey("u");
        bool lower = parsed.ContainsKey("lower") || parsed.ContainsKey("lo");
        bool digits = parsed.ContainsKey("digits") || parsed.ContainsKey("d");
        bool special = parsed.ContainsKey("special") || parsed.ContainsKey("s");
        string exclude = parsed.TryGetValue("exclude", out var e) ? e : 
                         parsed.TryGetValue("e", out var e2) ? e2 : null;
        bool noAmbiguous = parsed.ContainsKey("no-ambiguous");
        string output = parsed.TryGetValue("output", out var o) ? o :
                        parsed.TryGetValue("o", out var o2) ? o2 : null;

        if (!upper && !lower && !digits && !special)
            upper = lower = digits = special = true;

        if (noAmbiguous)
            exclude = (exclude ?? "") + AmbiguousChars;

        string charset;
        try
        {
            charset = BuildCharset(upper, lower, digits, special, exclude);
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            Environment.Exit(1);
            return;
        }

        if (length < 1 || count < 1)
        {
            Console.Error.WriteLine("Error: length and count must be at least 1.");
            Environment.Exit(1);
        }

        var passwords = new List<string>();
        for (int i=0; i<count; i++)
            passwords.Add(GeneratePassword(charset, length));

        if (output != null)
        {
            File.WriteAllLines(output, passwords);
            Console.WriteLine($"✅ Saved {count} passwords to {output}");
        }
        else
        {
            Console.WriteLine("\n🔐 Password Generator");
            Console.WriteLine($"Generating {count} passwords (length: {length})");
            for (int i=0; i<passwords.Count; i++)
                Console.WriteLine($"{i+1}. {passwords[i]}");
        }
    }

    static Dictionary<string, string> ParseArgs(string[] args)
    {
        var dict = new Dictionary<string, string>();
        for (int i=0; i<args.Length; i++)
        {
            if (args[i].StartsWith("--"))
            {
                string key = args[i].Substring(2);
                if (i+1 < args.Length && !args[i+1].StartsWith("--"))
                    dict[key] = args[++i];
                else
                    dict[key] = "";
            }
        }
        return dict;
    }
}
