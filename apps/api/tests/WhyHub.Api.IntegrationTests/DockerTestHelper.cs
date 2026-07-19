namespace WhyHub.Api.IntegrationTests;

using System.Diagnostics;

internal static class DockerTestHelper
{
    public static bool IsDockerAvailable()
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "docker",
                Arguments = "info",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            });

            return process?.WaitForExit(3000) == true && process.ExitCode == 0;
        }
        catch
        {
            return false;
        }
    }
}
