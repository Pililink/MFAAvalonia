# WJDR Tools Tab

This fork adds a MaaWJDR-specific tools page to MFAAvalonia. The page is intentionally thin: it keeps MFAAvalonia's task runtime unchanged and only centralizes development/debugging launchers.

## Entry

Build and run the desktop project:

```powershell
dotnet build .\MFAAvalonia.Desktop\MFAAvalonia.Desktop.csproj -c Debug --no-restore
.\bin\AnyCPU\Debug\MaaWJDR.exe
```

Open the side menu item named `无尽冬日工具`.

## Included Actions

- Start MaaDebugger through `npx -y @weinibuliu/maa-debugger@latest`
- Open MaaDebugger at `http://localhost:8011`
- Open MaaPipelineEditor
- Open MaaLogAnalyzer and MaaLogs
- Open MFAToolsPlus releases
- Open the detected `interface.json`, pipeline directory, MaaFramework runtime directory, and log directory
- Run `tools/resize_win32_window.py` when the MaaWJDR resize script is present

## Path Detection

The tools page checks the current executable directory first:

- `interface.json`
- `resource/pipeline`
- `runtimes/win-x64/native`
- `logs`, `debug`, `.maa`

It also checks `Resource/MaaWJDR/` for resource-directory installs. `MAA_FW_LIB_PATH` or `MAAFW_LIB_PATH` can override the MaaFramework runtime path.

## Next Step

The first version launches external web tools. A later version can embed WebView2 for MaaDebugger, MaaPipelineEditor, and log analyzers after the resource-collection MVP is stable.
