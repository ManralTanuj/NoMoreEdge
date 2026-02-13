using System;
using System.Windows.Forms;
using System.IO;
using System.Net;
using System.Diagnostics;
using Microsoft.Win32;

namespace NoMoreEdge
{
    static class NoMoreEdgeSetupForm
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>        
        [STAThread]
        public static void RunProcess(string filename, string arguments)
        {
            Process p = new Process
            {
                StartInfo = { UseShellExecute = true, FileName = filename, Arguments = arguments, WindowStyle = ProcessWindowStyle.Hidden }
            };
            p.Start();
        }
        public static void IfeoRegistryRemove()
        {
            RemoveIfeo("msedge.exe");
            RemoveIfeo("chrome.exe");
            RemoveIfeo("brave.exe");
        }
        private static void RemoveIfeo(string exeName)
        {
            try
            {
                Registry.LocalMachine.DeleteSubKeyTree(
                    @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + exeName,
                    false);
            }
            catch { }
        }


        public static void IfeoRegistryAdd(string settings)
        {
            string IfeoPath = "C:\\Program Files (x86)\\Microsoft\\NoMoreEdge\\NoMoreEdge.exe " + settings;

            // Edge
            AddIfeo("msedge.exe",
                @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe",
                IfeoPath);

            // Chrome
            AddIfeo("chrome.exe",
                @"C:\Program Files\Google\Chrome\Application\chrome.exe",
                IfeoPath);

            // Brave
            AddIfeo("brave.exe",
                @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe",
                IfeoPath);
        }
        private static void AddIfeo(string exeName, string fullPath, string debuggerPath)
        {
            try
            {
                RegistryKey rkey;

                string baseKey = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\" + exeName;

                rkey = Registry.LocalMachine.CreateSubKey(baseKey);
                rkey.SetValue("UseFilter", 1, RegistryValueKind.DWord);

                rkey = Registry.LocalMachine.CreateSubKey(baseKey + "\\0");
                rkey.SetValue("Debugger", debuggerPath);
                rkey.SetValue("FilterFullPath", fullPath);

                rkey.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to hook " + exeName + "\n" + ex.Message);
            }
        }


        public static void installApp(string targetPath, string settings)
        {
            IfeoRegistryAdd(settings);
            string filename = "cmd.exe";
            string arguments = "/c mklink " + @"/J " + "\"" + @"C:\Program Files (x86)\Microsoft\NoMoreEdge\Edge" + "\" " + "\"" + @"C:\Program Files (x86)\Microsoft\Edge\Application" + "\"";
            try
            {
                Directory.CreateDirectory(targetPath);
                using (var client = new WebClient())
                {
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    client.DownloadFile("https://github.com/HarshalKudale/NoMoreEdge/releases/download/1.7.1.0/NoMoreEdge.exe", Path.Combine(targetPath, "NoMoreEdge.exe"));
                }
            }
            catch (IOException iox)
            {
                Console.WriteLine(iox.Message);
                Console.WriteLine(iox.Message);
            }

            RunProcess(filename, arguments);
            MessageBox.Show("Installed NoMoreEdge - https://github.com/HarshalKudale/NoMoreEdge");

        }
        public static void updateApp(string targetPath, string engine)
        {
            if (Directory.Exists(targetPath))
            {
                try
                {
                    IfeoRegistryRemove();
                    IfeoRegistryAdd(engine);
                    MessageBox.Show("Setting Updated");
                }
                catch (Exception ex)
                {
                    throw new ArgumentException("NoMoreEdge not found" + ex);
                }
            }
            else
            {
                MessageBox.Show("NoMoreEdge is not installed");
            }

        }
        public static void uninstallApp(string targetPath)
        {
            if (Directory.Exists(targetPath))
            {
                try
                {
                    Directory.Delete(targetPath, true);
                }
                catch (IOException)
                {
                    Directory.Delete(targetPath, true);
                }
            }
            if (Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Image File Execution Options\\msedge.exe", true) != null)
            {
                IfeoRegistryRemove();
                MessageBox.Show("NoMoreEdge is Uninstalled");
            }
            else
                MessageBox.Show("NoMoreEdge is not installed");
        }
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

}