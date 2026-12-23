; Unstuck installer (Inno Setup 6). Built by setup\build.ps1, which passes
;   /DMajor=<whole-number version>  /DStage=<folder with the files to install>
; Per-user install, no admin rights and no .NET needed (Unstuck.Electron.exe's backend is self-contained).

#ifndef Major
  #define Major "0"
#endif
#ifndef Stage
  #define Stage "..\artifacts\installer\stage"
#endif

[Setup]
AppId={{3F6A2D1E-7C4B-4E0A-9B52-6E8D1C0A55B7}
AppName=Unstuck
AppVersion={#Major}
AppVerName=Unstuck v{#Major}
AppPublisher=MindAttic
AppPublisherURL=https://mindattic.github.io/Unstuck/
AppSupportURL=https://github.com/mindattic/Unstuck/issues
AppUpdatesURL=https://github.com/mindattic/Unstuck/releases
VersionInfoVersion={#Major}.0.0.0
DefaultDirName={localappdata}\Programs\Unstuck
DisableProgramGroupPage=yes
DisableDirPage=auto
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputBaseFilename=Unstuck-Setup-v{#Major}
SetupIconFile=..\assets\logo.ico
UninstallDisplayIcon={app}\Unstuck.Electron.exe
UninstallDisplayName=Unstuck
WizardStyle=modern
Compression=lzma2/ultra64
SolidCompression=yes
CloseApplications=no

[Tasks]
Name: startup; Description: "Start the Unstuck tray app when Windows starts (Ctrl+Alt+Break runs the recovery)"; Check: not SchedulerStartsTray
Name: desktopicon; Description: "Create an Unstuck desktop shortcut (runs the recovery once)"

[Files]
Source: "{#Stage}\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[InstallDelete]
; shortcuts the old script installer (Install-Unstuck.ps1, v1) made; this installer replaces them
Type: filesandordirs; Name: "{userprograms}\Unstuck"
Type: files; Name: "{userstartup}\Unstuck Tray.lnk"
Type: files; Name: "{userdesktop}\Unstuck.lnk"
; the WPF tray app older versions installed; Unstuck.Electron.exe replaces it
Type: files; Name: "{app}\UnstuckTaskbar.*"

[Icons]
Name: "{autoprograms}\Unstuck"; Filename: "{app}\unstuck.bat"; WorkingDir: "{app}"; IconFilename: "{app}\logo.ico"; Comment: "Recover a desktop that stopped responding to clicks"
Name: "{autoprograms}\Unstuck (check only)"; Filename: "{app}\unstuck.bat"; Parameters: "check"; WorkingDir: "{app}"; IconFilename: "{app}\logo.ico"; Comment: "Report what Unstuck would do, change nothing"
Name: "{autoprograms}\Unstuck Tray"; Filename: "{app}\Unstuck.Electron.exe"; WorkingDir: "{app}"; Comment: "Tray icon and the Ctrl+Alt+Break hotkey"
Name: "{autodesktop}\Unstuck"; Filename: "{app}\unstuck.bat"; WorkingDir: "{app}"; IconFilename: "{app}\logo.ico"; Comment: "Recover a desktop that stopped responding to clicks"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "Unstuck"; ValueData: """{app}\Unstuck.Electron.exe"""; Flags: uninsdeletevalue; Tasks: startup
; without the task, an older version's entry would still name the UnstuckTaskbar.exe removed above
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: none; ValueName: "Unstuck"; Flags: deletevalue; Tasks: not startup

[Run]
Filename: "{app}\Unstuck.Electron.exe"; WorkingDir: "{app}"; Description: "Start the Unstuck tray app now"; Flags: nowait postinstall; Check: not TrayRunning

[UninstallDelete]
; the Start menu shortcut the tray app keeps for itself (StartupRegistrar); it kept the WPF app's name
Type: files; Name: "{userprograms}\MindAttic\UnstuckTaskbar.lnk"
Type: dirifempty; Name: "{userprograms}\MindAttic"

[Messages]
FinishedLabel=Unstuck is in your tray.%n%nWhenever clicks stop working, press Ctrl+Alt+Break (or Ctrl+Alt+U). It works from any app, even when the mouse is dead.

[Code]
const
  { The tray app, its backend and the WPF app older versions installed, as PowerShell process names }
  TrayNames = '''Unstuck.Electron'',''Unstuck.UiHost'',''UnstuckTaskbar''';

var
  StopPage: TOutputProgressWizardPage;

function RunPowerShell(const Command: String): Integer;
begin
  if not Exec(ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe'),
    '-NoProfile -NonInteractive -Command "' + Command + '"', '', SW_HIDE, ewWaitUntilTerminated, Result) then
    Result := -1;
end;

procedure InitializeWizard;
begin
  StopPage := CreateOutputProgressPage('Stopping Unstuck', 'Setup is closing the Unstuck tray app so it can be replaced.');
end;

function SchedulerStartsTray: Boolean;
var
  Code: Integer;
begin
  { MindAttic.Scheduler's UnstuckTaskbar job already starts the tray app at sign-in; a Run entry would only race it }
  Result := Exec(ExpandConstant('{sys}\schtasks.exe'), '/Query /TN "\MindAttic\Scheduler\UnstuckTaskbar"', '',
    SW_HIDE, ewWaitUntilTerminated, Code) and (Code = 0);
end;

function StopTray: String;
var
  Dir: String;
begin
  { Stops this session's tray app, wherever it runs from, and waits until Windows has removed it: that can take over
    2 minutes on a busy disk, and until then its files are locked and a new copy exits at once, seeing it still there.
    Anything started again from the install folder meanwhile is stopped too. Another session's copy is left alone, but
    one running from the install folder locks its files (exit code 3). Returns '' or what went wrong. }
  Dir := ExpandConstant('{app}\');
  StringChangeEx(Dir, '''', '''''', True);
  case RunPowerShell(
    '$n = ' + TrayNames + '; $dir = ''' + Dir + '''; $s = (Get-Process -Id $PID).SessionId; ' +
    'function Mine { Get-Process $n -ErrorAction SilentlyContinue | Where-Object { $_.SessionId -eq $s } }; ' +
    'function Here($p) { $p.Path -and $p.Path.StartsWith($dir, [StringComparison]::OrdinalIgnoreCase) }; ' +
    '$ids = @(Mine | ForEach-Object { $_.Id }); $end = (Get-Date).AddSeconds(240); ' +
    'while ($left = @(Mine | Where-Object { $ids -contains $_.Id -or (Here $_) })) { ' +
      'if ((Get-Date) -gt $end) { exit 2 }; ' +
      '$left | Stop-Process -Force -ErrorAction SilentlyContinue; Start-Sleep -Milliseconds 500 }; ' +
    'if (@(Get-Process $n -ErrorAction SilentlyContinue | Where-Object { Here $_ })) { exit 3 }; exit 0') of
    0: Result := '';
    3: Result := 'The Unstuck tray app is running in another session of this account and locks its files. Exit it there, then try again.';
  else
    Result := 'The Unstuck tray app was told to stop but Windows has not removed it yet. Its hotkeys are off. Wait a few minutes, then try again.';
  end;
end;

function TrayRunning: Boolean;
begin
  { after StopTray, only a copy something else started, such as MindAttic.Scheduler's; two would fight over the hotkeys }
  Result := RunPowerShell('$s = (Get-Process -Id $PID).SessionId; ' +
    'if (@(Get-Process ' + TrayNames + ' -ErrorAction SilentlyContinue | Where-Object { $_.SessionId -eq $s })) { exit 10 }; exit 0') = 10;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  Old: String;
begin
  StopPage.SetText('Waiting for Windows to close it. On a busy disk this can take a few minutes.', '');
  StopPage.Show;
  try
    Result := StopTray;
  finally
    StopPage.Hide;
  end;
  if Result <> '' then
    Exit;
  { the old script installer's folder: remove it unless it's a build-from-source install (run.ps1 writes run.bat) }
  Old := 'C:\Apps\Unstuck';
  if FileExists(Old + '\Install-Unstuck.ps1') and not FileExists(Old + '\run.bat') then
    DelTree(Old, True, True, True);
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if (CurPageID = wpFinished) and TrayRunning then
    WizardForm.FinishedLabel.Caption := 'Unstuck is installed, but another copy of it is already running, so this one was not started.' + #13#10#13#10 +
      'To switch, exit that copy from its tray menu, then open Unstuck Tray from the Start menu.';
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Problem: String;
begin
  if CurUninstallStep <> usUninstall then
    Exit;
  Problem := StopTray;
  if Problem <> '' then
  begin
    SuppressibleMsgBox(Problem, mbError, MB_OK, IDOK);
    Abort;
  end;
end;
