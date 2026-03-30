using System.Configuration;
using System.Data;
using System.Windows;
using System.IO;
using Football.Shared;
using System.Collections.Generic;

namespace Football.WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            string tempFile = Path.Combine(Path.GetTempPath(), "football_players.txt");
            // if a path was passed as first arg, prefer it
            if (e.Args != null && e.Args.Length > 0)
            {
                var argPath = e.Args[0];
                if (!string.IsNullOrEmpty(argPath) && File.Exists(argPath)) tempFile = argPath;
            }

            if (File.Exists(tempFile))
            {
                try
                {
                    var lines = File.ReadAllLines(tempFile);
                    FootballDataStore.Players.Clear();
                    foreach (var line in lines)
                    {
                        var parts = line.Split('|');
                        if (parts.Length >= 3)
                        {
                            int.TryParse(parts[2], out int goals);
                            FootballDataStore.Players.Add(new FootballPlayer { Name = parts[0], Team = parts[1], Goals = goals });
                        }
                    }
                }
                catch { }
            }
        }
    }

}
