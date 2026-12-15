using System;
using System.Diagnostics;

namespace Runeforge.Editor.Services;

internal static class CliHelper
{
    public static void RunCommand(
        string command
        , string arguments
        , string workDir
        , Action<Process> configureAction = null)
    {
        var processInfo = new ProcessStartInfo
        {
            FileName = command,
            Arguments = arguments,
            WorkingDirectory = workDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };
        using var process = Process.Start(processInfo);
        if (process is null)
        {
            throw new InvalidOperationException($"Failed to start the process for command '{command} {arguments}' in directory '{workDir}'.");
        }

        configureAction?.Invoke(process);
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        process.WaitForExit();
        if (process.ExitCode != 0)
        {
            var errorOutput = process.StandardError.ReadToEnd();
            throw new InvalidOperationException($"Command '{command} {arguments}' failed with exit code {process.ExitCode}. Error output: {errorOutput}");
        }
    }

    public static void RunDotNetCommand(
        string arguments
        , string workDir
        , Action<Process> configureAction = null)
    {
        const string dotnetExecutable = "dotnet";
        RunCommand(dotnetExecutable, arguments, workDir, configureAction);
    }
}
