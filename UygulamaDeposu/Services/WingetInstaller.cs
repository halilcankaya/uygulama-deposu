using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.ComponentModel;

namespace UygulamaDeposu.Services
{
    public sealed class WingetInstaller
    {
        public async Task<WingetInstallResult> InstallAsync(string wingetId)
        {
            if (string.IsNullOrWhiteSpace(wingetId))
            {
                return new WingetInstallResult(
                    false, -1,
                    "Winget uygulama kimliği boş olamaz.",
                    "", "");
            }

            if (wingetId.IndexOfAny(new[] { '"', '\r', '\n' }) >= 0)
            {
                return new WingetInstallResult(
                    false, -1,
                    "Geçersiz Winget uygulama kimliği.",
                    "", "");
            }

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = "winget.exe",
                Arguments =
                    "install --id \"" + wingetId + "\"" +
                    " --exact" +
                    " --silent" +
                    " --accept-package-agreements" +
                    " --accept-source-agreements" +
                    " --disable-interactivity",

                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            using (Process process = new Process())
            {
                process.StartInfo = startInfo;

                try
                {
                    if (!process.Start())
                    {
                        return new WingetInstallResult(
                            false, -1,
                            "Winget işlemi başlatılamadı.",
                            "", "");
                    }

                    Task<string> outputTask =
                        process.StandardOutput.ReadToEndAsync();

                    Task<string> errorTask =
                        process.StandardError.ReadToEndAsync();

                    await Task.Run(() => process.WaitForExit())
                        .ConfigureAwait(false);

                    await Task.WhenAll(outputTask, errorTask)
                        .ConfigureAwait(false);

                    string output = outputTask.Result;
                    string error = errorTask.Result;

                    int exitCode = process.ExitCode;
                    bool success = exitCode == 0;

                    return new WingetInstallResult(
                        success,
                        exitCode,
                        success
                            ? "Kurulum işlemi başarıyla tamamlandı."
                            : "Kurulum başarısız oldu. Çıkış kodu: " + exitCode,
                        output,
                        error);
                }
                catch (Win32Exception)
                {
                    return new WingetInstallResult(
                        false, -1,
                        "Winget bulunamadı. Windows App Installer kurulu olmalı.",
                        "", "");
                }
                catch (Exception ex)
                {
                    return new WingetInstallResult(
                        false, -1,
                        "Kurulum sırasında hata oluştu: " + ex.Message,
                        "", "");
                }
            }
        }
    }

    public sealed class WingetInstallResult
    {
        public bool Success { get; private set; }
        public int ExitCode { get; private set; }
        public string Message { get; private set; }
        public string StandardOutput { get; private set; }
        public string StandardError { get; private set; }

        public WingetInstallResult(
            bool success,
            int exitCode,
            string message,
            string standardOutput,
            string standardError)
        {
            Success = success;
            ExitCode = exitCode;
            Message = message;
            StandardOutput = standardOutput;
            StandardError = standardError;
        }
    }
}