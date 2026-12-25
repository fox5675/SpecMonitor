; =====================================================================
;  Spec Monitor Server – Installer (Inno Setup 6) – OFFICIAL
;  Entwickler: Fox, mit Unterstützung von KI (Claude)
;  Wird von build_installer.bat gebaut – nicht von Hand nötig.
;
;  Ablauf: Sprache (Englisch vorausgewählt) -> Lizenz (erst nach ganz
;  unten scrollen zustimmbar) -> PawnIO-Prüfung (ohne PawnIO keine
;  Installation) -> Demo-Server entfernen (mit Nachfrage) -> Installation.
;  PawnIO ist NICHT enthalten und wird NICHT heruntergeladen.
; =====================================================================

#define AppVer "Official 0.1"
#define AppVerFile "Official_0.1"
#define AppVerNum "0.1.0.0"
#define AppName "Spec Monitor Server"
#define AppExe "SpecMonitorServer.exe"
; AppId der alten Demo-Installer (v1.1 – v1.4.2)
#define DemoAppId "{B7E2A1C4-5D3F-4E8A-9B21-6C0F7D4A2E91}"
; offizielle PawnIO-Webseite – fest eingebaut
#define PawnIOUrl "https://pawnio.eu"

[Setup]
AppId={{FC7AAA55-0700-42FB-816E-6710AB6072BE}
AppName={#AppName}
AppVersion={#AppVer}
AppVerName={#AppName} {#AppVer}
AppPublisher=Fox-Tech
AppComments=Fox, mit Unterstützung von KI (Claude) / Fox, with help from AI (Claude)
VersionInfoVersion={#AppVerNum}
VersionInfoProductTextVersion={#AppVer}
DefaultDirName={autopf}\Spec Monitor
DefaultGroupName=Spec Monitor
DisableProgramGroupPage=yes
OutputDir=..\Setup
OutputBaseFilename=SpecMonitorServer_Setup_{#AppVerFile}
Compression=lzma2/max
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
UninstallDisplayIcon={app}\{#AppExe}
SetupIconFile=..\server\SpecMonitor.Server\app.ico
UninstallDisplayName={#AppName}
WizardStyle=modern
; Sprachauswahl beim Start: Englisch ist vorausgewählt (erste Sprache unten), Deutsch wählbar
ShowLanguageDialog=yes
LanguageDetectionMethod=none
CloseApplications=no

[Languages]
Name: "en"; MessagesFile: "compiler:Default.isl"; LicenseFile: "License_en.txt"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"; LicenseFile: "Lizenz_de.txt"

[CustomMessages]
en.TaskAutostart=Start with Windows (recommended)
de.TaskAutostart=Mit Windows starten (empfohlen)
en.TaskDesktop=Desktop shortcut
de.TaskDesktop=Verknüpfung auf dem Desktop
en.StatusAutostart=Setting up autostart…
de.StatusAutostart=Richte Autostart ein…
en.RunNow=Start Spec Monitor Server now
de.RunNow=Spec Monitor Server jetzt starten
en.Uninstall=Uninstall Spec Monitor Server
de.Uninstall=Spec Monitor Server deinstallieren
en.LicenseScroll=Please read the whole license. You can only accept it after scrolling down to the very end.
de.LicenseScroll=Bitte lies die ganze Lizenz. Zustimmen kannst du erst, wenn du ganz nach unten gescrollt hast.
en.LicenseDone=You have read the license to the end. You can now accept it.
de.LicenseDone=Du hast die Lizenz bis zum Ende gelesen. Jetzt kannst du zustimmen.
en.NoSilent=Spec Monitor Server cannot be installed silently.%nPlease start the setup normally.
de.NoSilent=Spec Monitor Server kann nicht still installiert werden.%nBitte das Setup normal starten.
en.PawnTitle=PawnIO driver
de.PawnTitle=Treiber PawnIO
en.PawnSub=Spec Monitor needs the free PawnIO driver to read the sensors.
de.PawnSub=Spec Monitor braucht den kostenlosen Treiber PawnIO zum Auslesen der Sensoren.
en.PawnMissing=✖  PawnIO was NOT found on this PC.%n%nSpec Monitor needs PawnIO for CPU temperature, CPU clock and motherboard fans. Without PawnIO, Spec Monitor cannot be installed.%n%n1. Click "Open pawnio.eu" and install PawnIO from the official website.%n2. Come back here. Setup checks automatically every few seconds – or click "Scan again".%n3. As soon as PawnIO is detected, setup continues by itself.
de.PawnMissing=✖  PawnIO wurde auf diesem PC NICHT gefunden.%n%nSpec Monitor braucht PawnIO für CPU-Temperatur, CPU-Takt und die Mainboard-Lüfter. Ohne PawnIO kann Spec Monitor nicht installiert werden.%n%n1. Auf „pawnio.eu öffnen“ klicken und PawnIO von der offiziellen Webseite installieren.%n2. Hierher zurückkommen. Das Setup prüft alle paar Sekunden von selbst – oder auf „Neu scannen“ klicken.%n3. Sobald PawnIO erkannt wurde, geht es von selbst weiter.
en.PawnFound=✔  PawnIO was detected. Continuing…
de.PawnFound=✔  PawnIO wurde erkannt. Es geht weiter…
en.PawnOpen=Open pawnio.eu
de.PawnOpen=pawnio.eu öffnen
en.PawnScan=Scan again
de.PawnScan=Neu scannen
en.PawnAsk=ERROR: The PawnIO driver is missing.%n%nSpec Monitor cannot be installed without PawnIO.%n%nInstall PawnIO now?%n%nYes = open the official website pawnio.eu%nNo = cancel setup (nothing will be installed)
de.PawnAsk=FEHLER: Der Treiber PawnIO fehlt.%n%nOhne PawnIO kann Spec Monitor nicht installiert werden.%n%nPawnIO jetzt installieren?%n%nJa = offizielle Webseite pawnio.eu öffnen%nNein = Setup abbrechen (es wird nichts installiert)
en.PawnStillMissing=PawnIO has not been found yet.%n%nPlease install PawnIO first, then click "Scan again".%nIf you just installed it and it is still not found, restart the PC and start the setup again.
de.PawnStillMissing=PawnIO wurde noch nicht gefunden.%n%nBitte zuerst PawnIO installieren und dann auf „Neu scannen“ klicken.%nWurde es gerade installiert und trotzdem nicht gefunden, den PC neu starten und das Setup erneut öffnen.
en.Aborted=Setup has been cancelled. Nothing was installed.
de.Aborted=Das Setup wurde abgebrochen. Es wurde nichts installiert.
en.DemoAsk=An old DEMO version of Spec Monitor Server is installed on this PC.%n%nDemo versions do not work together with the official version and use the same ports.%n%nRemove the demo version now?%n%nYes = remove the demo and continue%nNo = cancel setup (nothing will be installed)
de.DemoAsk=Auf diesem PC ist eine alte DEMO-Version von Spec Monitor Server installiert.%n%nDemo-Versionen funktionieren nicht mit der offiziellen Version zusammen und nutzen dieselben Ports.%n%nDemo-Version jetzt entfernen?%n%nJa = Demo entfernen und weitermachen%nNein = Setup abbrechen (es wird nichts installiert)
en.DemoFail=The demo version could not be removed.%nPlease uninstall "Spec Monitor Server" via Windows Settings > Apps and then start this setup again.
de.DemoFail=Die Demo-Version konnte nicht entfernt werden.%nBitte „Spec Monitor Server“ über Windows-Einstellungen > Apps deinstallieren und dieses Setup danach erneut starten.

[Tasks]
Name: "autostart"; Description: "{cm:TaskAutostart}"
Name: "desktopicon"; Description: "{cm:TaskDesktop}"; Flags: unchecked

[INI]
; gewählte Sprache an den Server weitergeben
Filename: "{app}\settings.ini"; Section: "General"; Key: "Language"; String: "{language}"; Flags: uninsdeleteentry

[Files]
; Das fertige Programm inkl. .NET (self-contained) – kein extra .NET nötig. PawnIO ist NICHT enthalten.
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; Lizenzen (Spec Monitor + Software von Dritten) – Deutsch und Englisch
Source: "Lizenzen.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\{cm:Uninstall}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Parameters: "--set-language {language}"; Flags: runhidden waituntilterminated
Filename: "{app}\{#AppExe}"; Parameters: "--set-autostart"; StatusMsg: "{cm:StatusAutostart}"; Tasks: autostart; Flags: runhidden waituntilterminated
Filename: "{app}\{#AppExe}"; Description: "{cm:RunNow}"; Flags: postinstall nowait skipifsilent

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM {#AppExe}"; Flags: runhidden waituntilterminated; RunOnceId: "StopServer"
Filename: "{app}\{#AppExe}"; Parameters: "--cleanup"; Flags: runhidden waituntilterminated; RunOnceId: "Cleanup"

[Code]
{ ---------------------------------------------------------------- Windows-Funktionen }
type
  TScrollInfo = record
    cbSize: LongWord;
    fMask: LongWord;
    nMin: Integer;
    nMax: Integer;
    nPage: LongWord;
    nPos: Integer;
    nTrackPos: Integer;
  end;

function SetTimer(hWnd: LongWord; nIDEvent, uElapse: LongWord; lpTimerFunc: LongWord): LongWord;
  external 'SetTimer@user32.dll stdcall';
function KillTimer(hWnd: LongWord; uIDEvent: LongWord): Integer;
  external 'KillTimer@user32.dll stdcall';
function GetScrollInfo(hWnd: HWND; nBar: Integer; var lpsi: TScrollInfo): Integer;
  external 'GetScrollInfo@user32.dll stdcall';

const
  SB_VERT = 1;
  SIF_ALL = 23;

var
  LicenseRead: Boolean;      { wurde die Lizenz bis zum Ende gescrollt? }
  LicenseTimer: LongWord;
  PawnTimer: LongWord;
  AskTimer: LongWord;
  PawnAsked: Boolean;
  PawnDone: Boolean;
  ExitNow: Boolean;          { Setup ohne Rückfrage beenden }
  PawnPage: TWizardPage;
  PawnStatus: TNewStaticText;
  PawnBtnOpen: TNewButton;
  PawnBtnScan: TNewButton;

{ ---------------------------------------------------------------- PawnIO }
function PawnIOInstalled: Boolean;
begin
  Result := RegKeyExists(HKLM, 'SYSTEM\CurrentControlSet\Services\PawnIO')
         or RegKeyExists(HKLM64, 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO')
         or RegKeyExists(HKLM32, 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\PawnIO');
end;

{ öffnet NUR die fest eingebaute offizielle Webseite }
procedure OpenPawnIOSite;
var
  Err: Integer;
begin
  ShellExec('open', '{#PawnIOUrl}', '', '', SW_SHOWNORMAL, ewNoWait, Err);
end;

procedure StopTimer(var T: LongWord);
begin
  if T <> 0 then
  begin
    KillTimer(0, T);
    T := 0;
  end;
end;

{ Setup sofort beenden – es wurde noch nichts installiert }
procedure AbortSetup;
begin
  StopTimer(LicenseTimer);
  StopTimer(PawnTimer);
  StopTimer(AskTimer);
  MsgBox(CustomMessage('Aborted'), mbInformation, MB_OK);
  ExitNow := True;
  WizardForm.Close;
end;

procedure PawnFoundGoOn;
begin
  if PawnDone then Exit;
  PawnDone := True;
  StopTimer(PawnTimer);
  PawnStatus.Caption := CustomMessage('PawnFound');
  PawnStatus.Font.Color := clGreen;
  WizardForm.NextButton.Enabled := True;
  WizardForm.NextButton.OnClick(WizardForm.NextButton);   { automatisch weiter }
end;

procedure PawnTimerProc(Arg1, Arg2, Arg3, Arg4: LongWord);
begin
  if (WizardForm.CurPageID = PawnPage.ID) and PawnIOInstalled then PawnFoundGoOn;
end;

{ Die Frage erst stellen, wenn die Seite sichtbar ist }
procedure AskTimerProc(Arg1, Arg2, Arg3, Arg4: LongWord);
begin
  StopTimer(AskTimer);
  if WizardForm.CurPageID <> PawnPage.ID then Exit;
  if PawnIOInstalled then begin PawnFoundGoOn; Exit; end;
  if PawnAsked then Exit;
  PawnAsked := True;
  if MsgBox(CustomMessage('PawnAsk'), mbError, MB_YESNO) = IDYES then
    OpenPawnIOSite
  else
    AbortSetup;
end;

procedure PawnOpenClick(Sender: TObject);
begin
  OpenPawnIOSite;
end;

procedure PawnScanClick(Sender: TObject);
begin
  if PawnIOInstalled then
    PawnFoundGoOn
  else
    MsgBox(CustomMessage('PawnStillMissing'), mbError, MB_OK);
end;

{ ---------------------------------------------------------------- Lizenz: erst nach ganz unten scrollen }
function LicenseAtEnd: Boolean;
var
  SI: TScrollInfo;
begin
  SI.cbSize := 28;   { Größe der Struktur in Bytes }
  SI.fMask := SIF_ALL;
  if GetScrollInfo(WizardForm.LicenseMemo.Handle, SB_VERT, SI) = 0 then
    Result := True     { keine Scrollleiste = alles sichtbar }
  else
    Result := (SI.nMax <= 0) or (SI.nPos + Integer(SI.nPage) >= SI.nMax - 1);
end;

procedure LicenseTimerProc(Arg1, Arg2, Arg3, Arg4: LongWord);
begin
  if WizardForm.CurPageID <> wpLicense then Exit;
  if LicenseAtEnd then
  begin
    LicenseRead := True;
    StopTimer(LicenseTimer);
    WizardForm.LicenseAcceptedRadio.Enabled := True;
    WizardForm.LicenseLabel1.Caption := CustomMessage('LicenseDone');
  end;
end;

{ ---------------------------------------------------------------- Setup-Ereignisse }
function InitializeSetup: Boolean;
begin
  { Stilles Installieren würde Lizenz und PawnIO-Prüfung überspringen – nicht erlaubt }
  if WizardSilent then
  begin
    MsgBox(CustomMessage('NoSilent'), mbError, MB_OK);
    Result := False;
  end
  else
    Result := True;
end;

procedure InitializeWizard;
begin
  PawnPage := CreateCustomPage(wpLicense, CustomMessage('PawnTitle'), CustomMessage('PawnSub'));

  PawnStatus := TNewStaticText.Create(PawnPage);
  PawnStatus.Parent := PawnPage.Surface;
  PawnStatus.AutoSize := False;
  PawnStatus.WordWrap := True;
  PawnStatus.Left := 0;
  PawnStatus.Top := 0;
  PawnStatus.Width := PawnPage.SurfaceWidth;
  PawnStatus.Height := ScaleY(150);
  PawnStatus.Caption := CustomMessage('PawnMissing');

  PawnBtnOpen := TNewButton.Create(PawnPage);
  PawnBtnOpen.Parent := PawnPage.Surface;
  PawnBtnOpen.Left := 0;
  PawnBtnOpen.Top := PawnStatus.Top + PawnStatus.Height + ScaleY(10);
  PawnBtnOpen.Width := ScaleX(150);
  PawnBtnOpen.Height := ScaleY(28);
  PawnBtnOpen.Caption := CustomMessage('PawnOpen');
  PawnBtnOpen.OnClick := @PawnOpenClick;

  PawnBtnScan := TNewButton.Create(PawnPage);
  PawnBtnScan.Parent := PawnPage.Surface;
  PawnBtnScan.Left := PawnBtnOpen.Left + PawnBtnOpen.Width + ScaleX(10);
  PawnBtnScan.Top := PawnBtnOpen.Top;
  PawnBtnScan.Width := ScaleX(150);
  PawnBtnScan.Height := ScaleY(28);
  PawnBtnScan.Caption := CustomMessage('PawnScan');
  PawnBtnScan.OnClick := @PawnScanClick;
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  { Ist PawnIO schon installiert, geht es ohne Halt weiter }
  Result := (PawnPage <> nil) and (PageID = PawnPage.ID) and PawnIOInstalled;
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID <> wpLicense then StopTimer(LicenseTimer);
  if CurPageID <> PawnPage.ID then begin StopTimer(PawnTimer); StopTimer(AskTimer); end;

  if CurPageID = wpLicense then
  begin
    if LicenseRead then
    begin
      WizardForm.LicenseAcceptedRadio.Enabled := True;
      WizardForm.LicenseLabel1.Caption := CustomMessage('LicenseDone');
    end
    else
    begin
      WizardForm.LicenseNotAcceptedRadio.Checked := True;
      WizardForm.LicenseAcceptedRadio.Enabled := False;   { erst nach ganz unten scrollen }
      WizardForm.LicenseLabel1.Caption := CustomMessage('LicenseScroll');
      if LicenseTimer = 0 then LicenseTimer := SetTimer(0, 0, 250, CreateCallback(@LicenseTimerProc));
    end;
  end;

  if CurPageID = PawnPage.ID then
  begin
    PawnDone := False;
    PawnStatus.Caption := CustomMessage('PawnMissing');
    PawnStatus.Font.Color := clRed;
    WizardForm.NextButton.Enabled := False;   { weiter nur mit PawnIO }
    if PawnTimer = 0 then PawnTimer := SetTimer(0, 0, 2000, CreateCallback(@PawnTimerProc));
    if AskTimer = 0 then AskTimer := SetTimer(0, 0, 300, CreateCallback(@AskTimerProc));
  end;
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := True;
  if (CurPageID = wpLicense) and not LicenseRead then Result := False;
  if (PawnPage <> nil) and (CurPageID = PawnPage.ID) and not PawnIOInstalled then
  begin
    MsgBox(CustomMessage('PawnStillMissing'), mbError, MB_OK);
    Result := False;
  end;
end;

procedure CancelButtonClick(CurPageID: Integer; var Cancel, Confirm: Boolean);
begin
  if ExitNow then Confirm := False;
end;

{ ---------------------------------------------------------------- Demo-Version finden und entfernen }
function DemoUninstallString(var S: String): Boolean;
var
  Key: String;
begin
  Key := 'SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\{#DemoAppId}_is1';
  Result := RegQueryStringValue(HKLM64, Key, 'UninstallString', S)
         or RegQueryStringValue(HKLM32, Key, 'UninstallString', S);
end;

function RemoveDemo: Boolean;
var
  S: String;
  Code, I: Integer;
begin
  Result := True;
  if not DemoUninstallString(S) then Exit;     { keine Demo installiert }
  if MsgBox(CustomMessage('DemoAsk'), mbConfirmation, MB_YESNO) <> IDYES then
  begin
    Result := False;
    Exit;
  end;
  Exec(RemoveQuotes(S), '/VERYSILENT /SUPPRESSMSGBOXES /NORESTART', '', SW_HIDE, ewWaitUntilTerminated, Code);
  { warten, bis die Demo wirklich weg ist (max. 30 s) }
  for I := 1 to 60 do
  begin
    if not DemoUninstallString(S) then Exit;
    Sleep(500);
  end;
  Result := not DemoUninstallString(S);
  if not Result then MsgBox(CustomMessage('DemoFail'), mbError, MB_OK);
end;

{ Letzte Kontrolle direkt vor dem Kopieren der Dateien }
function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Result := '';
  { 1. ohne PawnIO keine Installation – auch nicht auf Umwegen }
  if not PawnIOInstalled then
  begin
    Result := CustomMessage('PawnStillMissing');
    Exit;
  end;
  { 2. alte Demo-Version entfernen (mit Nachfrage) }
  if not RemoveDemo then
  begin
    Result := CustomMessage('Aborted');
    Exit;
  end;
  { 3. läuft der Server noch (z. B. bei einem Update), wird er vorher beendet }
  Exec(ExpandConstant('{sys}\taskkill.exe'), '/F /IM {#AppExe}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Sleep(500);
end;

procedure DeinitializeSetup;
begin
  StopTimer(LicenseTimer);
  StopTimer(PawnTimer);
  StopTimer(AskTimer);
end;
