using CounterStrike2GSI;
using CounterStrike2GSI.EventMessages;
using System.Diagnostics;
using System.IO;

namespace cs2_finisher_sounds
{
    internal class Program
    {
        static bool roundJustWon;
        static GameStateListener? listener;
        static string soundpadDirectory = "";
        static string soundIndex = "1";

        static void Finisher()
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "cmd.exe";
            psi.WorkingDirectory = soundpadDirectory;
            psi.Arguments = "/C Soundpad -rc DoPlaySound(" + soundIndex + ")";
            psi.RedirectStandardOutput = true;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            using (Process process = Process.Start(psi))
            {
                process.WaitForExit();
            }
        }







        static void Main(string[] args)
        {
            string soundpadDirectoryFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sound.pad");
            string[] lines = File.ReadAllLines(soundpadDirectoryFile);
            soundpadDirectory = lines[0];
            soundIndex = lines[1];

            listener = new GameStateListener(3000);
            listener.PlayerGotKill += KillEvent;
            listener.RoundUpdated += RoundUpdatedEvent;
            listener.RoundConcluded += RoundEndEvent;

            if (!listener.Start())
            {
                Console.WriteLine("GameStateListener could not start. Try running this program as Administrator. Exiting.");
                Console.ReadLine();
            }

            Console.WriteLine("GSI is listening!");

            Console.WriteLine("Press PGDN to quit");
            do
            {
                while (!Console.KeyAvailable)
                {
                    Thread.Sleep(100);
                }
            } while (Console.ReadKey(true).Key != ConsoleKey.PageDown);
        }

        static void KillEvent(PlayerGotKill killEvent)
        {
            Console.WriteLine(killEvent.Player.Name);
            if(roundJustWon)
            {
                Console.WriteLine("Last kill of round was mine!");
                Finisher();
            }
        }

        static void RoundUpdatedEvent(RoundUpdated changeEvent)
        {
            if (changeEvent.New.Phase == CounterStrike2GSI.Nodes.Phase.Freezetime)
            {
                Console.WriteLine("Round started");
                roundJustWon = false;
            }
        }

        static void RoundEndEvent(RoundConcluded endEvent)
        {
            if (endEvent.RoundConclusionReason == CounterStrike2GSI.Nodes.RoundConclusion.T_Win_Elimination || endEvent.RoundConclusionReason == CounterStrike2GSI.Nodes.RoundConclusion.CT_Win_Elimination)
            {
                roundJustWon = true;
                Console.WriteLine("Round won");
            }
        }
    }
}
