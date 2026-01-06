Option Strict On
Option Explicit On

Imports System.Diagnostics
Imports System.Drawing
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports DeltaPatch.Core

Namespace DeltaPatch.App
    Public Partial Class MainForm
        Inherits Form

        Private ReadOnly _createViewModel As CreatePatchViewModel
        Private ReadOnly _applyViewModel As ApplyPatchViewModel
        Private ReadOnly _toolTip As ToolTip
        Private _lastLogMessage As String
        Private _xdeltaAvailable As Boolean
        Private _xdeltaPath As String
        Private _buildInProgress As Boolean
        Private _settingThemeState As Boolean
        Private _lastWindowSaveUtc As DateTime
        Private _pendingWindowBounds As Rectangle?
        Private _pendingWindowState As FormWindowState?

        Private ReadOnly Property IsCreateDirectoryPatch As Boolean
            Get
                Return CreateFolderRadio.Checked
            End Get
        End Property

        Private ReadOnly Property IsApplyDirectoryPatch As Boolean
            Get
                Return ApplyFolderRadio.Checked
            End Get
        End Property

        Public Sub New()
            InitializeComponent()
            ApplyWindowSettings()
            _toolTip = New ToolTip() With {
                .AutoPopDelay = 8000,
                .InitialDelay = 400,
                .ReshowDelay = 120,
                .ShowAlways = True
            }
            ConfigureTooltips()
            _createViewModel = New CreatePatchViewModel()
            _applyViewModel = New ApplyPatchViewModel()
        End Sub

        Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            _settingThemeState = True
            Dim preferredMode As SystemColorMode = ThemeSettings.GetPreferredColorMode()
            DarkThemeCheckBox.Checked = preferredMode = SystemColorMode.Dark
            _settingThemeState = False
            Text = "DeltaPatch " & GetVersionLabel()
            UpdateCreateMode()
            UpdateApplyMode()
            UpdateCreateSigningState()
            UpdateApplySigningState()
            EnsureXDeltaAvailable()
            ThemeManager.ApplyTheme(Me, preferredMode)
        End Sub

        Private Sub MainForm_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
            SaveWindowSettings(True)
        End Sub

        Private Sub MainForm_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
            BeginInvoke(New Action(Sub()
                                       ApplyPendingWindowSettings()
                                       SaveWindowSettings(True)
                                   End Sub))
        End Sub

        Private Sub MainForm_Move(sender As Object, e As EventArgs) Handles MyBase.Move
            SaveWindowSettings(False)
        End Sub

        Private Sub MainForm_ResizeEnd(sender As Object, e As EventArgs) Handles MyBase.ResizeEnd
            SaveWindowSettings(False)
        End Sub

        Private Sub MainForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
            If WindowState <> FormWindowState.Normal Then
                SaveWindowSettings(False)
            End If
        End Sub

        Private Sub DarkThemeCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles DarkThemeCheckBox.CheckedChanged
            If _settingThemeState Then
                Return
            End If

            Dim mode As SystemColorMode = If(DarkThemeCheckBox.Checked, SystemColorMode.Dark, SystemColorMode.Classic)
            ThemeSettings.SavePreferredColorMode(mode)
            AppendLog("Theme preference set to " & mode.ToString())

            Dim result As DialogResult = MessageBox.Show(Me, "Theme changes apply after restarting DeltaPatch. Restart now?", "Theme", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                Application.Restart()
            End If
        End Sub

        Private Sub CreateModeRadio_CheckedChanged(sender As Object, e As EventArgs) Handles CreateFileRadio.CheckedChanged, CreateFolderRadio.CheckedChanged
            UpdateCreateMode()
        End Sub

        Private Sub ApplyModeRadio_CheckedChanged(sender As Object, e As EventArgs) Handles ApplyFileRadio.CheckedChanged, ApplyFolderRadio.CheckedChanged
            UpdateApplyMode()
        End Sub

        Private Sub CreateSignCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles CreateSignCheckBox.CheckedChanged
            UpdateCreateSigningState()
        End Sub

        Private Sub ApplyVerifySignatureCheckBox_CheckedChanged(sender As Object, e As EventArgs) Handles ApplyVerifySignatureCheckBox.CheckedChanged
            UpdateApplySigningState()
        End Sub

        Private Sub BrowseXDeltaButton_Click(sender As Object, e As EventArgs) Handles BrowseXDeltaButton.Click
            Using dialog As New OpenFileDialog()
                dialog.Filter = "xdelta3.exe (xdelta3.exe)|xdelta3.exe|Executable (*.exe)|*.exe|All files (*.*)|*.*"
                dialog.Title = "Select xdelta3.exe"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    If Not TrySetXDelta(dialog.FileName) Then
                        MessageBox.Show(Me, "The selected xdelta3.exe could not be executed.", "xdelta3.exe", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            End Using
        End Sub

        Private Async Sub BuildXDeltaButton_Click(sender As Object, e As EventArgs) Handles BuildXDeltaButton.Click
            If _buildInProgress Then
                Return
            End If

            Dim scriptPath As String = FindBuildScriptPath()
            If String.IsNullOrWhiteSpace(scriptPath) Then
                AppendLog("Build script not found. Run scripts\build-xdelta.ps1 from the repo root.")
                MessageBox.Show(Me, "Build script not found. Run scripts\build-xdelta.ps1 from the repo root.", "Build xdelta3", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            _buildInProgress = True
            BrowseXDeltaButton.Enabled = False
            BuildXDeltaButton.Enabled = False
            SetBusy(True)
            AppendLog("Building xdelta3 from source...")

            Dim exitCode As Integer = Await RunBuildScriptAsync(scriptPath)

            SetBusy(False)
            BrowseXDeltaButton.Enabled = True
            BuildXDeltaButton.Enabled = True
            _buildInProgress = False

            If exitCode = 0 Then
                AppendLog("Build completed. Searching for xdelta3.exe...")
                Dim builtPath As String = GetExpectedBuiltPath(scriptPath)
                If Not String.IsNullOrWhiteSpace(builtPath) AndAlso File.Exists(builtPath) Then
                    If Not TrySetXDelta(builtPath) Then
                        MessageBox.Show(Me, "Build completed, but xdelta3.exe could not be executed. Verify the output path.", "Build xdelta3", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                Else
                    EnsureXDeltaAvailable()
                    If Not _xdeltaAvailable Then
                        MessageBox.Show(Me, "Build succeeded, but xdelta3.exe was not found. Verify the output path.", "Build xdelta3", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    End If
                End If
            Else
                AppendLog("Build failed with exit code " & exitCode.ToString())
                MessageBox.Show(Me, "Build failed. Check the event log for details.", "Build xdelta3", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End Sub

        Private Sub CreateOldBrowseButton_Click(sender As Object, e As EventArgs) Handles CreateOldBrowseButton.Click
            If IsCreateDirectoryPatch Then
                Using dialog As New FolderBrowserDialog()
                    dialog.Description = "Select the old folder"
                    dialog.UseDescriptionForTitle = True
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        CreateOldTextBox.Text = dialog.SelectedPath
                    End If
                End Using
            Else
                Using dialog As New OpenFileDialog()
                    dialog.Filter = "All files (*.*)|*.*|Executable (*.exe)|*.exe"
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        CreateOldTextBox.Text = dialog.FileName
                    End If
                End Using
            End If
        End Sub

        Private Sub CreateNewBrowseButton_Click(sender As Object, e As EventArgs) Handles CreateNewBrowseButton.Click
            If IsCreateDirectoryPatch Then
                Using dialog As New FolderBrowserDialog()
                    dialog.Description = "Select the new folder"
                    dialog.UseDescriptionForTitle = True
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        CreateNewTextBox.Text = dialog.SelectedPath
                    End If
                End Using
            Else
                Using dialog As New OpenFileDialog()
                    dialog.Filter = "All files (*.*)|*.*|Executable (*.exe)|*.exe"
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        CreateNewTextBox.Text = dialog.FileName
                    End If
                End Using
            End If
        End Sub

        Private Sub CreateOutputBrowseButton_Click(sender As Object, e As EventArgs) Handles CreateOutputBrowseButton.Click
            Using dialog As New SaveFileDialog()
                dialog.Filter = "Delta patch (*.dpatch)|*.dpatch|All files (*.*)|*.*"
                dialog.DefaultExt = "dpatch"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    CreateOutputTextBox.Text = dialog.FileName
                End If
            End Using
        End Sub

        Private Sub ApplyInstalledBrowseButton_Click(sender As Object, e As EventArgs) Handles ApplyInstalledBrowseButton.Click
            If IsApplyDirectoryPatch Then
                Using dialog As New FolderBrowserDialog()
                    dialog.Description = "Select the installed folder"
                    dialog.UseDescriptionForTitle = True
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        ApplyInstalledTextBox.Text = dialog.SelectedPath
                    End If
                End Using
            Else
                Using dialog As New OpenFileDialog()
                    dialog.Filter = "All files (*.*)|*.*|Executable (*.exe)|*.exe"
                    If dialog.ShowDialog(Me) = DialogResult.OK Then
                        ApplyInstalledTextBox.Text = dialog.FileName
                    End If
                End Using
            End If
        End Sub

        Private Sub ApplyPatchBrowseButton_Click(sender As Object, e As EventArgs) Handles ApplyPatchBrowseButton.Click
            Using dialog As New OpenFileDialog()
                dialog.Filter = "Delta patch (*.dpatch)|*.dpatch|All files (*.*)|*.*"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    ApplyPatchTextBox.Text = dialog.FileName
                End If
            End Using
        End Sub

        Private Sub CreateSigningKeyBrowseButton_Click(sender As Object, e As EventArgs) Handles CreateSigningKeyBrowseButton.Click
            Using dialog As New OpenFileDialog()
                dialog.Filter = "Key file (*.pfx;*.p12;*.pem;*.key)|*.pfx;*.p12;*.pem;*.key|All files (*.*)|*.*"
                dialog.Title = "Select signing key"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    CreateSigningKeyTextBox.Text = dialog.FileName
                End If
            End Using
        End Sub

        Private Sub ApplyPublicKeyBrowseButton_Click(sender As Object, e As EventArgs) Handles ApplyPublicKeyBrowseButton.Click
            Using dialog As New OpenFileDialog()
                dialog.Filter = "Public key (*.cer;*.crt;*.pem;*.pub)|*.cer;*.crt;*.pem;*.pub|All files (*.*)|*.*"
                dialog.Title = "Select public key"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    ApplyPublicKeyTextBox.Text = dialog.FileName
                End If
            End Using
        End Sub

        Private Async Sub CreatePatchButton_Click(sender As Object, e As EventArgs) Handles CreatePatchButton.Click
            If CreateSignCheckBox.Checked AndAlso String.IsNullOrWhiteSpace(CreateSigningKeyTextBox.Text) Then
                MessageBox.Show(Me, "Signing key path is required when signing is enabled.", "Create Patch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim request As New CreatePatchRequest With {
                .OldFilePath = CreateOldTextBox.Text,
                .NewFilePath = CreateNewTextBox.Text,
                .OutputPatchPath = CreateOutputTextBox.Text,
                .AppId = CreateAppIdTextBox.Text,
                .OldVersion = CreateOldVersionTextBox.Text,
                .NewVersion = CreateNewVersionTextBox.Text,
                .Compression = "zip",
                .IsDirectoryPatch = IsCreateDirectoryPatch,
                .SigningKeyPath = If(CreateSignCheckBox.Checked, CreateSigningKeyTextBox.Text, Nothing),
                .SigningKeyPassword = If(CreateSignCheckBox.Checked, CreateSigningPasswordTextBox.Text, Nothing)
            }

            AppendLog("Create patch started.")
            Dim progress As New Progress(Of PatchProgress)(AddressOf UpdateProgress)
            SetBusy(True)

            Dim result As PatchResult = Await _createViewModel.CreatePatchAsync(request, progress, CancellationToken.None)
            SetBusy(False)
            AppendLog(result.Message)
            PatchHistoryService.RecordCreate(request, result)
            ShowResult(result, "Create Patch")
        End Sub

        Private Async Sub ApplyPatchButton_Click(sender As Object, e As EventArgs) Handles ApplyPatchButton.Click
            If ApplyVerifySignatureCheckBox.Checked AndAlso String.IsNullOrWhiteSpace(ApplyPublicKeyTextBox.Text) Then
                MessageBox.Show(Me, "Public key path is required when signature verification is enabled.", "Apply Patch", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim request As New ApplyPatchRequest With {
                .InstalledFilePath = ApplyInstalledTextBox.Text,
                .PatchPath = ApplyPatchTextBox.Text,
                .IsDirectoryPatch = IsApplyDirectoryPatch,
                .DryRun = ApplyDryRunCheckBox.Checked,
                .AllowReboot = ApplyAllowRebootCheckBox.Checked,
                .PublicKeyPath = If(ApplyVerifySignatureCheckBox.Checked, ApplyPublicKeyTextBox.Text, Nothing)
            }

            AppendLog("Apply patch started.")
            Dim progress As New Progress(Of PatchProgress)(AddressOf UpdateProgress)
            SetBusy(True)

            Dim result As PatchResult = Await _applyViewModel.ApplyPatchAsync(request, progress, CancellationToken.None)
            SetBusy(False)
            AppendLog(result.Message)
            PatchHistoryService.RecordApply(request, result)
            ShowResult(result, "Apply Patch")
        End Sub

        Private Sub ClearLogButton_Click(sender As Object, e As EventArgs) Handles ClearLogButton.Click
            EventLogTextBox.Clear()
            _lastLogMessage = Nothing
            AppendLog("Event log cleared.")
        End Sub

        Private Sub ExportLogButton_Click(sender As Object, e As EventArgs) Handles ExportLogButton.Click
            Using dialog As New SaveFileDialog()
                dialog.Filter = "Log file (*.log)|*.log|Text file (*.txt)|*.txt|All files (*.*)|*.*"
                dialog.DefaultExt = "log"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    File.WriteAllText(dialog.FileName, EventLogTextBox.Text)
                    AppendLog("Event log exported to: " & dialog.FileName)
                End If
            End Using
        End Sub

        Private Sub ExportHistoryButton_Click(sender As Object, e As EventArgs) Handles ExportHistoryButton.Click
            Using dialog As New SaveFileDialog()
                dialog.Filter = "History log (*.jsonl)|*.jsonl|Text file (*.txt)|*.txt|All files (*.*)|*.*"
                dialog.DefaultExt = "jsonl"
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    Dim exported As Boolean = PatchHistoryService.ExportHistory(dialog.FileName)
                    If exported Then
                        AppendLog("Patch history exported to: " & dialog.FileName)
                    Else
                        MessageBox.Show(Me, "No patch history was found to export.", "Export History", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End If
            End Using
        End Sub

        Private Sub UpdateProgress(info As PatchProgress)
            StatusLabel.Text = info.Message
            Dim value As Integer = Math.Max(0, Math.Min(100, info.Percent))
            ProgressBar.Value = value
            AppendLog(info.Message)
        End Sub

        Private Sub ShowResult(result As PatchResult, title As String)
            Dim icon As MessageBoxIcon = If(result.Success, MessageBoxIcon.Information, MessageBoxIcon.Error)
            MessageBox.Show(Me, result.Message, title, MessageBoxButtons.OK, icon)
        End Sub

        Private Sub SetBusy(isBusy As Boolean)
            MainTabs.Enabled = Not isBusy AndAlso _xdeltaAvailable
            UseWaitCursor = isBusy
            ProgressBar.Value = 0
        End Sub

        Private Sub AppendLog(message As String)
            If String.IsNullOrWhiteSpace(message) Then
                Return
            End If

            If String.Equals(message, _lastLogMessage, StringComparison.Ordinal) Then
                Return
            End If

            _lastLogMessage = message
            Dim timestamp As String = DateTime.Now.ToString("HH:mm:ss")
            EventLogTextBox.AppendText("[" & timestamp & "] " & message & Environment.NewLine)
        End Sub

        Private Sub AppendLogSafe(message As String)
            If InvokeRequired Then
                BeginInvoke(New Action(Of String)(AddressOf AppendLog), message)
            Else
                AppendLog(message)
            End If
        End Sub

        Private Sub UpdateCreateMode()
            Dim isDirectory As Boolean = IsCreateDirectoryPatch
            CreateOldLabel.Text = If(isDirectory, "Old folder", "Old file")
            CreateNewLabel.Text = If(isDirectory, "New folder", "New file")
        End Sub

        Private Sub UpdateApplyMode()
            Dim isDirectory As Boolean = IsApplyDirectoryPatch
            ApplyInstalledLabel.Text = If(isDirectory, "Installed folder", "Installed file")
        End Sub

        Private Sub UpdateCreateSigningState()
            Dim enabled As Boolean = CreateSignCheckBox.Checked
            CreateSigningKeyTextBox.Enabled = enabled
            CreateSigningKeyBrowseButton.Enabled = enabled
            CreateSigningPasswordTextBox.Enabled = enabled
            CreateSigningPasswordLabel.Enabled = enabled
        End Sub

        Private Sub UpdateApplySigningState()
            Dim enabled As Boolean = ApplyVerifySignatureCheckBox.Checked
            ApplyPublicKeyTextBox.Enabled = enabled
            ApplyPublicKeyBrowseButton.Enabled = enabled
            ApplyPublicKeyLabel.Enabled = enabled
        End Sub

        Private Function GetVersionLabel() As String
            Dim version As String = Application.ProductVersion
            If String.IsNullOrWhiteSpace(version) Then
                Return "v0.0.0"
            End If
            Return "v" & version
        End Function

        Private Sub ApplyWindowSettings()
            Dim settings As AppSettingsModel = AppSettings.Load()
            If settings.WindowWidth.HasValue AndAlso settings.WindowHeight.HasValue AndAlso settings.WindowWidth.Value > 0 AndAlso settings.WindowHeight.Value > 0 Then
                Dim bounds As New Rectangle(settings.WindowX.GetValueOrDefault(), settings.WindowY.GetValueOrDefault(), settings.WindowWidth.Value, settings.WindowHeight.Value)
                If IsOnScreen(bounds) Then
                    _pendingWindowBounds = bounds
                End If
            End If

            If String.Equals(settings.WindowState, FormWindowState.Maximized.ToString(), StringComparison.OrdinalIgnoreCase) Then
                _pendingWindowState = FormWindowState.Maximized
            Else
                _pendingWindowState = FormWindowState.Normal
            End If

            ApplyPendingWindowSettings()
        End Sub

        Private Sub ApplyPendingWindowSettings()
            If _pendingWindowBounds.HasValue Then
                StartPosition = FormStartPosition.Manual
                Bounds = _pendingWindowBounds.Value
            End If

            If _pendingWindowState.HasValue AndAlso _pendingWindowState.Value = FormWindowState.Maximized Then
                WindowState = FormWindowState.Maximized
            End If
        End Sub

        Private Sub SaveWindowSettings(forceSave As Boolean)
            If IsDisposed OrElse Not IsHandleCreated Then
                Return
            End If

            If Not forceSave Then
                Dim now As DateTime = DateTime.UtcNow
                If (now - _lastWindowSaveUtc) < TimeSpan.FromSeconds(1) Then
                    Return
                End If
                _lastWindowSaveUtc = now
            End If

            Dim settings As AppSettingsModel = AppSettings.Load()
            Dim bounds As Rectangle = If(WindowState = FormWindowState.Normal, Bounds, RestoreBounds)
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then
                bounds = New Rectangle(Left, Top, Width, Height)
            End If
            If bounds.Width <= 0 OrElse bounds.Height <= 0 Then
                Return
            End If

            Dim state As FormWindowState = If(WindowState = FormWindowState.Minimized, FormWindowState.Normal, WindowState)
            settings.WindowX = bounds.X
            settings.WindowY = bounds.Y
            settings.WindowWidth = bounds.Width
            settings.WindowHeight = bounds.Height
            settings.WindowState = state.ToString()
            AppSettings.Save(settings)
        End Sub

        Private Function IsOnScreen(bounds As Rectangle) As Boolean
            For Each screen As Screen In Screen.AllScreens
                If screen.WorkingArea.IntersectsWith(bounds) Then
                    Return True
                End If
            Next
            Return False
        End Function

        Private Sub ConfigureTooltips()
            SetToolTip(CreateOldTextBox, "Old file or folder to compare against.")
            SetToolTip(CreateNewTextBox, "New file or folder to create the patch from.")
            SetToolTip(CreateOutputTextBox, "Output path for the .dpatch file.")
            SetToolTip(CreateAppIdTextBox, "Optional application identifier stored in the manifest.")
            SetToolTip(CreateOldVersionTextBox, "Optional version string for the old file or folder.")
            SetToolTip(CreateNewVersionTextBox, "Optional version string for the new file or folder.")
            SetToolTip(CreateSigningKeyTextBox, "Private key for signing the patch manifest (PFX/P12/PEM).")
            SetToolTip(CreateSigningPasswordTextBox, "Password for the private key, if required.")

            SetToolTip(ApplyInstalledTextBox, "Installed file or folder to patch.")
            SetToolTip(ApplyPatchTextBox, "Patch package (.dpatch) to apply.")
            SetToolTip(ApplyPublicKeyTextBox, "Public key used to verify the patch signature.")
            SetToolTip(EventLogTextBox, "Read-only event log for patch activity.")

            SetToolTip(CreateFileRadio, "Create a patch for a single file.")
            SetToolTip(CreateFolderRadio, "Create a patch for an entire folder.")
            SetToolTip(ApplyFileRadio, "Apply a patch to a single file.")
            SetToolTip(ApplyFolderRadio, "Apply a patch to an entire folder.")
            SetToolTip(CreateSignCheckBox, "Enable signing for the patch manifest.")
            SetToolTip(ApplyVerifySignatureCheckBox, "Verify the patch signature before applying.")
            SetToolTip(ApplyDryRunCheckBox, "Validate the patch without changing any files.")
            SetToolTip(ApplyAllowRebootCheckBox, "Allow replacing or deleting files on reboot if they are in use.")
            SetToolTip(DarkThemeCheckBox, "Toggle dark theme (restart required).")

            SetToolTip(BrowseXDeltaButton, "Browse to an existing xdelta3.exe on disk.")
            SetToolTip(BuildXDeltaButton, "Build xdelta3.exe from source using the included script.")

            SetToolTip(CreateOldBrowseButton, "Browse for the old file or folder.")
            SetToolTip(CreateNewBrowseButton, "Browse for the new file or folder.")
            SetToolTip(CreateOutputBrowseButton, "Choose where to save the patch file.")
            SetToolTip(CreateSigningKeyBrowseButton, "Browse for the signing key file.")
            SetToolTip(CreatePatchButton, "Create a patch package from the selected inputs.")

            SetToolTip(ApplyInstalledBrowseButton, "Browse for the installed file or folder.")
            SetToolTip(ApplyPatchBrowseButton, "Browse for a .dpatch file.")
            SetToolTip(ApplyPublicKeyBrowseButton, "Browse for the public key file.")
            SetToolTip(ApplyPatchButton, "Apply the patch to the selected target.")

            SetToolTip(ExportHistoryButton, "Export patch history as a JSONL log.")
            SetToolTip(ExportLogButton, "Export the current event log.")
            SetToolTip(ClearLogButton, "Clear the event log output.")
        End Sub

        Private Sub SetToolTip(control As Control, text As String)
            If control Is Nothing OrElse String.IsNullOrWhiteSpace(text) Then
                Return
            End If

            _toolTip.SetToolTip(control, text)
            For Each child As Control In control.Controls
                _toolTip.SetToolTip(child, text)
            Next
        End Sub

        Private Sub EnsureXDeltaAvailable()
            Dim found As String = XDeltaLocator.FindXDelta()
            If String.IsNullOrWhiteSpace(found) Then
                ShowXDeltaMissing()
                Return
            End If

            If Not TrySetXDelta(found) Then
                ShowXDeltaMissing()
            End If
        End Sub

        Private Function TrySetXDelta(path As String) As Boolean
            If String.IsNullOrWhiteSpace(path) OrElse Not File.Exists(path) Then
                AppendLog("xdelta3.exe not found at: " & path)
                Return False
            End If

            If Not VerifyXDeltaExecutable(path) Then
                AppendLog("xdelta3.exe failed verification. Ensure the binary runs outside the app.")
                Return False
            End If

            _xdeltaAvailable = True
            _xdeltaPath = path
            _createViewModel.SetXDeltaPath(path)
            _applyViewModel.SetXDeltaPath(path)
            XDeltaLocator.SaveConfiguredPath(path)

            XDeltaMissingPanel.Visible = False
            MainTabs.Enabled = True
            StatusLabel.Text = "Ready"
            AppendLog("Using xdelta3: " & path)
            Return True
        End Function

        Private Sub ShowXDeltaMissing()
            _xdeltaAvailable = False
            _xdeltaPath = Nothing
            XDeltaMissingPanel.Visible = True
            XDeltaMissingPanel.BringToFront()
            MainTabs.Enabled = False
            StatusLabel.Text = "xdelta3.exe not found"
            AppendLog("xdelta3.exe not found. Browse for the executable or build it from source.")
        End Sub

        Private Function FindBuildScriptPath() As String
            Dim current As DirectoryInfo = New DirectoryInfo(AppContext.BaseDirectory)
            For index As Integer = 0 To 10
                Dim candidate As String = Path.Combine(current.FullName, "scripts", "build-xdelta.ps1")
                If File.Exists(candidate) Then
                    Return candidate
                End If
                If current.Parent Is Nothing Then
                    Exit For
                End If
                current = current.Parent
            Next
            Return Nothing
        End Function

        Private Function GetExpectedBuiltPath(scriptPath As String) As String
            Dim scriptsDir As String = Path.GetDirectoryName(scriptPath)
            If String.IsNullOrWhiteSpace(scriptsDir) Then
                Return Nothing
            End If

            Dim repoRoot As DirectoryInfo = Directory.GetParent(scriptsDir)
            If repoRoot Is Nothing Then
                Return Nothing
            End If

            Return Path.Combine(repoRoot.FullName, "src", "DeltaPatch", "App", "xdelta3.exe")
        End Function

        Private Async Function RunBuildScriptAsync(scriptPath As String) As Task(Of Integer)
            Dim psi As New ProcessStartInfo With {
                .FileName = "powershell",
                .Arguments = "-NoProfile -ExecutionPolicy Bypass -File """ & scriptPath & """",
                .WorkingDirectory = Path.GetDirectoryName(scriptPath),
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }

            Using proc As New Process()
                proc.StartInfo = psi
                AddHandler proc.OutputDataReceived, Sub(sender, args)
                                                         If Not String.IsNullOrWhiteSpace(args.Data) Then
                                                             AppendLogSafe(args.Data)
                                                         End If
                                                     End Sub
                AddHandler proc.ErrorDataReceived, Sub(sender, args)
                                                        If Not String.IsNullOrWhiteSpace(args.Data) Then
                                                            AppendLogSafe(args.Data)
                                                        End If
                                                    End Sub

                proc.Start()
                proc.BeginOutputReadLine()
                proc.BeginErrorReadLine()
                Await Task.Run(Sub() proc.WaitForExit())
                Return proc.ExitCode
            End Using
        End Function

        Private Function VerifyXDeltaExecutable(xdeltaPath As String) As Boolean
            Dim tempDir As String = Path.Combine(Path.GetTempPath(), "DeltaPatch_XDeltaTest_" & Guid.NewGuid().ToString("N"))
            Dim oldPath As String = Path.Combine(tempDir, "old.txt")
            Dim newPath As String = Path.Combine(tempDir, "new.txt")
            Dim deltaPath As String = Path.Combine(tempDir, "delta.bin")
            Dim outPath As String = Path.Combine(tempDir, "out.txt")

            Try
                Directory.CreateDirectory(tempDir)
                File.WriteAllText(oldPath, "hello")
                File.WriteAllText(newPath, "hello world")

                Dim encodeResult As ProcessResult = RunProcess(xdeltaPath, "-e -s """ & oldPath & """ """ & newPath & """ """ & deltaPath & """")
                If encodeResult.ExitCode <> 0 Then
                    AppendLog("xdelta3.exe verification encode failed: " & encodeResult.Output.Trim())
                    Return False
                End If

                Dim decodeResult As ProcessResult = RunProcess(xdeltaPath, "-d -s """ & oldPath & """ """ & deltaPath & """ """ & outPath & """")
                If decodeResult.ExitCode <> 0 Then
                    AppendLog("xdelta3.exe verification decode failed: " & decodeResult.Output.Trim())
                    Return False
                End If

                If Not File.Exists(outPath) Then
                    AppendLog("xdelta3.exe verification failed: output file was not created.")
                    Return False
                End If

                Dim newText As String = File.ReadAllText(newPath)
                Dim outText As String = File.ReadAllText(outPath)
                If Not String.Equals(newText, outText, StringComparison.Ordinal) Then
                    AppendLog("xdelta3.exe verification failed: output mismatch.")
                    Return False
                End If
            Catch ex As Exception
                AppendLog("xdelta3.exe verification error: " & ex.Message)
                Return False
            Finally
                If Directory.Exists(tempDir) Then
                    Directory.Delete(tempDir, True)
                End If
            End Try

            Return True
        End Function

        Private Function RunProcess(fileName As String, arguments As String) As ProcessResult
            Dim psi As New ProcessStartInfo With {
                .FileName = fileName,
                .Arguments = arguments,
                .UseShellExecute = False,
                .RedirectStandardOutput = True,
                .RedirectStandardError = True,
                .CreateNoWindow = True
            }

            Using proc As Process = Process.Start(psi)
                Dim stdout As String = proc.StandardOutput.ReadToEnd()
                Dim stderr As String = proc.StandardError.ReadToEnd()
                proc.WaitForExit()
                Dim output As String = If(String.IsNullOrWhiteSpace(stderr), stdout, stderr)
                Return New ProcessResult(proc.ExitCode, output)
            End Using
        End Function

        Private Structure ProcessResult
            Public Sub New(exitCode As Integer, output As String)
                Me.ExitCode = exitCode
                Me.Output = output
            End Sub

            Public Property ExitCode As Integer
            Public Property Output As String
        End Structure
    End Class
End Namespace
