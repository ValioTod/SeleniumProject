using System.Diagnostics;
using System.Net.Http;
using NUnit.Framework;

namespace Tests
{
    // This runs ONCE before all tests and starts the local web server.
    // After all tests finish, it shuts the server down.
    [SetUpFixture]
    public class GlobalSetup
    {
        private static Process _webAppProcess;

        [OneTimeSetUp]
        public void StartWebServer()
        {
            // Figure out where the WebApp project is (relative to test output folder)
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var solutionRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", ".."));
            var webAppProject = Path.Combine(solutionRoot, "WebApp", "WebApp.csproj");

            // Start the web server as a background process
            _webAppProcess = new Process();
            _webAppProcess.StartInfo = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"run --project \"{webAppProject}\"",
                WorkingDirectory = solutionRoot,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };
            _webAppProcess.Start();

            // Wait until the server is actually ready to accept requests
            WaitForServerToStart("http://localhost:5000", timeoutSeconds: 30);
        }

        private void WaitForServerToStart(string url, int timeoutSeconds)
        {
            using var client = new HttpClient();
            for (int i = 0; i < timeoutSeconds; i++)
            {
                try
                {
                    var response = client.GetAsync(url).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Web server is ready!");
                        return;
                    }
                }
                catch
                {
                    // Server not ready yet, keep waiting
                }
                Thread.Sleep(1000);
            }
            throw new Exception("Web server did not start within the timeout period.");
        }

        [OneTimeTearDown]
        public void StopWebServer()
        {
            if (_webAppProcess != null && !_webAppProcess.HasExited)
            {
                _webAppProcess.Kill(true);
                _webAppProcess.Dispose();
            }
        }
    }
}
