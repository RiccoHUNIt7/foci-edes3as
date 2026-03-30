using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter number of players:");
        if (!int.TryParse(Console.ReadLine(), out int count)) return;

        var lines = new List<string>();

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"Player {i + 1} name:");
            string name = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Team:");
            string team = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("Goals:");
            int.TryParse(Console.ReadLine(), out int goals);

            lines.Add($"{name}|{team}|{goals}");
        }

        string tempFile = Path.Combine(Path.GetTempPath(), "football_players.txt");
        File.WriteAllLines(tempFile, lines);

        Console.WriteLine($"Data written to {tempFile}. Press any key to launch WPF...");
        Console.ReadKey();

        string exeName = "Football.WPF.exe";
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        string[] candidates = new[]
        {
            Path.Combine(baseDir, "..\\..\\..\\WpfApp1\\bin\\Debug\\net10.0-windows", exeName),
            Path.Combine(baseDir, "..\\..\\..\\WpfApp1\\bin\\Debug\\net10.0-windows\\win-x64", exeName),
            Path.Combine(baseDir, "..\\..\\..\\WpfApp1\\bin\\Release\\net10.0-windows", exeName),
            Path.Combine(baseDir, "..\\..\\..\\WpfApp1\\bin\\Debug\\net7.0-windows", exeName)
        };

        string found = null;
        foreach (var c in candidates)
        {
            try { var full = Path.GetFullPath(c); if (File.Exists(full)) { found = full; break; } } catch { }
        }

        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo();
            psi.Arguments = '"' + tempFile + '"';
            psi.UseShellExecute = false;
            if (found != null)
            {
                psi.FileName = found;
            }
            else
            {
                psi.FileName = exeName; 
            }
            System.Diagnostics.Process.Start(psi);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to start WPF application. Tried paths:");
            foreach (var c in candidates) Console.WriteLine("  " + c);
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
