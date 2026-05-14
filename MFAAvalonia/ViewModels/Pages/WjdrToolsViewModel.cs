using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MFAAvalonia.Extensions;
using MFAAvalonia.Helper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace MFAAvalonia.ViewModels.Pages;

public partial class WjdrToolsViewModel : ViewModelBase
{
    private const string MaaDebuggerPackage = "@weinibuliu/maa-debugger@latest";
    private const string MaaDebuggerUrl = "http://localhost:8011";
    private const string MaaPipelineEditorUrl = "https://mpe.codax.site/stable/";
    private const string MaaLogAnalyzerUrl = "https://mla.maafw.com";
    private const string MaaLogsUrl = "https://maalogs.maafw.com";
    private const string MfaToolsPlusUrl = "https://github.com/SweetSmellFox/MFAToolsPlus/releases/latest";

    [ObservableProperty] private string _appRoot = string.Empty;
    [ObservableProperty] private string _interfacePath = string.Empty;
    [ObservableProperty] private string _pipelinePath = string.Empty;
    [ObservableProperty] private string _maaFrameworkPath = string.Empty;
    [ObservableProperty] private string _logPaths = string.Empty;
    [ObservableProperty] private string _status = "Ready.";

    public WjdrToolsViewModel()
    {
        Refresh();
    }

    [RelayCommand]
    private void Refresh()
    {
        var root = AppContext.BaseDirectory;
        AppRoot = root;
        InterfacePath = FindFirstExistingFile(
            Path.Combine(root, "interface.json"),
            Path.Combine(root, "Resource", "MaaWJDR", "interface.json"));
        PipelinePath = FindFirstExistingDirectory(
            Path.Combine(root, "resource", "pipeline"),
            Path.Combine(root, "Resource", "MaaWJDR", "resource", "pipeline"));
        MaaFrameworkPath = FindMaaFrameworkPath(root);
        LogPaths = string.Join(Environment.NewLine, FindLogDirectories(root));
        Status = "Paths refreshed.";
    }

    [RelayCommand]
    private void StartMaaDebugger()
    {
        var libPath = MaaFrameworkPath;
        if (string.IsNullOrWhiteSpace(libPath) || !Directory.Exists(libPath))
        {
            SetWarning("MaaFramework runtime path was not found.");
            return;
        }

        var npx = OperatingSystem.IsWindows() ? "npx.cmd" : "npx";
        var args = $"-y {MaaDebuggerPackage} --host 127.0.0.1 --port 8011 --lib-path \"{libPath}\" --log-file";
        if (!TryStartProcess(npx, args, AppRoot))
        {
            return;
        }

        OpenUrl(MaaDebuggerUrl);
        SetInfo("MaaDebugger is starting on http://localhost:8011.");
    }

    [RelayCommand]
    private void OpenMaaDebugger()
    {
        OpenUrl(MaaDebuggerUrl);
    }

    [RelayCommand]
    private void OpenPipelineEditor()
    {
        OpenUrl(MaaPipelineEditorUrl);
    }

    [RelayCommand]
    private void OpenMaaLogAnalyzer()
    {
        OpenUrl(MaaLogAnalyzerUrl);
    }

    [RelayCommand]
    private void OpenMaaLogs()
    {
        OpenUrl(MaaLogsUrl);
    }

    [RelayCommand]
    private void OpenMfaToolsPlus()
    {
        OpenUrl(MfaToolsPlusUrl);
    }

    [RelayCommand]
    private void OpenAppRoot()
    {
        OpenPath(AppRoot);
    }

    [RelayCommand]
    private void OpenInterface()
    {
        OpenPath(InterfacePath);
    }

    [RelayCommand]
    private void OpenPipelineDirectory()
    {
        OpenPath(PipelinePath);
    }

    [RelayCommand]
    private void OpenMaaFrameworkDirectory()
    {
        OpenPath(MaaFrameworkPath);
    }

    [RelayCommand]
    private void OpenFirstLogDirectory()
    {
        var first = FindLogDirectories(AppRoot).FirstOrDefault();
        if (first == null)
        {
            SetWarning("No log directory was found.");
            return;
        }

        OpenPath(first);
    }

    [RelayCommand]
    private void ResizeWeChatWindow()
    {
        var script = FindResizeScript(AppRoot);
        if (script == null)
        {
            SetWarning("resize_win32_window.py was not found. Put it under tools/ or Resource/MaaWJDR/tools/.");
            return;
        }

        TryStartProcess("python", $"\"{script}\"", Path.GetDirectoryName(script) ?? AppRoot);
    }

    private static string FindFirstExistingFile(params string[] paths)
    {
        return paths.FirstOrDefault(File.Exists) ?? paths[0];
    }

    private static string FindFirstExistingDirectory(params string[] paths)
    {
        return paths.FirstOrDefault(Directory.Exists) ?? paths[0];
    }

    private static string FindMaaFrameworkPath(string root)
    {
        var candidates = new[]
        {
            Environment.GetEnvironmentVariable("MAA_FW_LIB_PATH"),
            Environment.GetEnvironmentVariable("MAAFW_LIB_PATH"),
            Path.Combine(root, "runtimes", "win-x64", "native"),
            Path.Combine(root, "maafw"),
            root,
        }.Where(path => !string.IsNullOrWhiteSpace(path)).Cast<string>();

        return candidates.FirstOrDefault(path =>
            Directory.Exists(path) &&
            (File.Exists(Path.Combine(path, "MaaFramework.dll")) ||
             File.Exists(Path.Combine(path, "libMaaFramework.so")) ||
             File.Exists(Path.Combine(path, "libMaaFramework.dylib")))) ?? string.Empty;
    }

    private static IEnumerable<string> FindLogDirectories(string root)
    {
        return new[]
        {
            Path.Combine(root, "logs"),
            Path.Combine(root, "debug"),
            Path.Combine(root, ".maa"),
            Path.Combine(root, "Resource", "MaaWJDR", "logs"),
            Path.Combine(root, "Resource", "MaaWJDR", "debug"),
        }.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase);
    }

    private static string? FindResizeScript(string root)
    {
        var candidates = new List<string>
        {
            Path.Combine(root, "tools", "resize_win32_window.py"),
            Path.Combine(root, "Resource", "MaaWJDR", "tools", "resize_win32_window.py"),
            Path.Combine(Directory.GetCurrentDirectory(), "tools", "resize_win32_window.py"),
        };

        for (var dir = new DirectoryInfo(root); dir != null; dir = dir.Parent)
        {
            candidates.Add(Path.Combine(dir.FullName, "MaaWJDR", "tools", "resize_win32_window.py"));
        }

        return candidates.FirstOrDefault(File.Exists);
    }

    private void OpenUrl(string url)
    {
        TryStartProcess(url);
    }

    private void OpenPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            SetWarning("Path is empty.");
            return;
        }

        if (!File.Exists(path) && !Directory.Exists(path))
        {
            SetWarning($"Path does not exist: {path}");
            return;
        }

        TryStartProcess(path);
    }

    private bool TryStartProcess(string fileName, string arguments = "", string? workingDirectory = null)
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                WorkingDirectory = string.IsNullOrWhiteSpace(workingDirectory) ? AppRoot : workingDirectory,
            };
            Process.Start(startInfo);
            return true;
        }
        catch (Exception ex)
        {
            LoggerHelper.Warning($"WJDR tool launch failed: {fileName} {arguments} | {ex.Message}");
            SetWarning($"Launch failed: {ex.Message}");
            return false;
        }
    }

    private void SetInfo(string message)
    {
        Status = message;
        ToastHelper.Info("WJDR Tools", message);
    }

    private void SetWarning(string message)
    {
        Status = message;
        ToastHelper.Warn("WJDR Tools", message);
    }
}
