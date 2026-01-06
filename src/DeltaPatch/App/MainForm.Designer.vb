Option Strict On
Option Explicit On

Namespace DeltaPatch.App
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Public Partial Class MainForm
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer

        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then
                    components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MainForm))
            MainSplit = New System.Windows.Forms.SplitContainer()
            XDeltaMissingPanel = New System.Windows.Forms.Panel()
            XDeltaMissingLayout = New System.Windows.Forms.TableLayoutPanel()
            XDeltaMissingTitleLabel = New System.Windows.Forms.Label()
            XDeltaMissingInfoLabel = New System.Windows.Forms.Label()
            XDeltaMissingButtonPanel = New System.Windows.Forms.FlowLayoutPanel()
            BrowseXDeltaButton = New System.Windows.Forms.Button()
            BuildXDeltaButton = New System.Windows.Forms.Button()
            MainTabs = New System.Windows.Forms.TabControl()
            CreateTab = New System.Windows.Forms.TabPage()
            CreateLayout = New System.Windows.Forms.TableLayoutPanel()
            CreateModePanel = New System.Windows.Forms.FlowLayoutPanel()
            CreateModeLabel = New System.Windows.Forms.Label()
            CreateFileRadio = New System.Windows.Forms.RadioButton()
            CreateFolderRadio = New System.Windows.Forms.RadioButton()
            CreateOldLabel = New System.Windows.Forms.Label()
            CreateOldTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateOldBrowseButton = New System.Windows.Forms.Button()
            CreateNewLabel = New System.Windows.Forms.Label()
            CreateNewTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateNewBrowseButton = New System.Windows.Forms.Button()
            CreateOutputLabel = New System.Windows.Forms.Label()
            CreateOutputTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateOutputBrowseButton = New System.Windows.Forms.Button()
            CreateAppIdLabel = New System.Windows.Forms.Label()
            CreateAppIdTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateOldVersionLabel = New System.Windows.Forms.Label()
            CreateOldVersionTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateNewVersionLabel = New System.Windows.Forms.Label()
            CreateNewVersionTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateSignCheckBox = New System.Windows.Forms.CheckBox()
            CreateSigningKeyLabel = New System.Windows.Forms.Label()
            CreateSigningKeyTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateSigningKeyBrowseButton = New System.Windows.Forms.Button()
            CreateSigningPasswordLabel = New System.Windows.Forms.Label()
            CreateSigningPasswordTextBox = New DeltaPatch.App.ThemedTextBox()
            CreateActionPanel = New System.Windows.Forms.FlowLayoutPanel()
            CreatePatchButton = New System.Windows.Forms.Button()
            ApplyTab = New System.Windows.Forms.TabPage()
            ApplyLayout = New System.Windows.Forms.TableLayoutPanel()
            ApplyModePanel = New System.Windows.Forms.FlowLayoutPanel()
            ApplyModeLabel = New System.Windows.Forms.Label()
            ApplyFileRadio = New System.Windows.Forms.RadioButton()
            ApplyFolderRadio = New System.Windows.Forms.RadioButton()
            ApplyInstalledLabel = New System.Windows.Forms.Label()
            ApplyInstalledTextBox = New DeltaPatch.App.ThemedTextBox()
            ApplyInstalledBrowseButton = New System.Windows.Forms.Button()
            ApplyPatchLabel = New System.Windows.Forms.Label()
            ApplyPatchTextBox = New DeltaPatch.App.ThemedTextBox()
            ApplyPatchBrowseButton = New System.Windows.Forms.Button()
            ApplyVerifySignatureCheckBox = New System.Windows.Forms.CheckBox()
            ApplyPublicKeyLabel = New System.Windows.Forms.Label()
            ApplyPublicKeyTextBox = New DeltaPatch.App.ThemedTextBox()
            ApplyPublicKeyBrowseButton = New System.Windows.Forms.Button()
            ApplyDryRunCheckBox = New System.Windows.Forms.CheckBox()
            ApplyAllowRebootCheckBox = New System.Windows.Forms.CheckBox()
            ApplyActionPanel = New System.Windows.Forms.FlowLayoutPanel()
            ApplyPatchButton = New System.Windows.Forms.Button()
            EventLogGroupBox = New DeltaPatch.App.ThemedGroupBox()
            EventLogLayout = New System.Windows.Forms.TableLayoutPanel()
            EventLogActionPanel = New System.Windows.Forms.FlowLayoutPanel()
            ClearLogButton = New System.Windows.Forms.Button()
            ExportLogButton = New System.Windows.Forms.Button()
            ExportHistoryButton = New System.Windows.Forms.Button()
            DarkThemeCheckBox = New System.Windows.Forms.CheckBox()
            EventLogTextBox = New DeltaPatch.App.ThemedTextBox()
            StatusStrip = New System.Windows.Forms.StatusStrip()
            StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
            StatusSpacer = New System.Windows.Forms.ToolStripStatusLabel()
            ProgressBar = New System.Windows.Forms.ToolStripProgressBar()
            CType(MainSplit, ComponentModel.ISupportInitialize).BeginInit()
            MainSplit.Panel1.SuspendLayout()
            MainSplit.Panel2.SuspendLayout()
            MainSplit.SuspendLayout()
            XDeltaMissingPanel.SuspendLayout()
            XDeltaMissingLayout.SuspendLayout()
            XDeltaMissingButtonPanel.SuspendLayout()
            MainTabs.SuspendLayout()
            CreateTab.SuspendLayout()
            CreateLayout.SuspendLayout()
            CreateModePanel.SuspendLayout()
            CreateActionPanel.SuspendLayout()
            ApplyTab.SuspendLayout()
            ApplyLayout.SuspendLayout()
            ApplyModePanel.SuspendLayout()
            ApplyActionPanel.SuspendLayout()
            EventLogGroupBox.SuspendLayout()
            EventLogLayout.SuspendLayout()
            EventLogActionPanel.SuspendLayout()
            StatusStrip.SuspendLayout()
            SuspendLayout()
            ' 
            ' MainSplit
            ' 
            MainSplit.Dock = System.Windows.Forms.DockStyle.Fill
            MainSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
            MainSplit.Location = New System.Drawing.Point(0, 0)
            MainSplit.Name = "MainSplit"
            MainSplit.Orientation = System.Windows.Forms.Orientation.Horizontal
            ' 
            ' MainSplit.Panel1
            ' 
            MainSplit.Panel1.Controls.Add(XDeltaMissingPanel)
            MainSplit.Panel1.Controls.Add(MainTabs)
            ' 
            ' MainSplit.Panel2
            ' 
            MainSplit.Panel2.Controls.Add(EventLogGroupBox)
            MainSplit.Panel2MinSize = 120
            MainSplit.Size = New System.Drawing.Size(900, 578)
            MainSplit.SplitterDistance = 400
            MainSplit.TabIndex = 0
            ' 
            ' XDeltaMissingPanel
            ' 
            XDeltaMissingPanel.Controls.Add(XDeltaMissingLayout)
            XDeltaMissingPanel.Dock = System.Windows.Forms.DockStyle.Fill
            XDeltaMissingPanel.Location = New System.Drawing.Point(0, 0)
            XDeltaMissingPanel.Name = "XDeltaMissingPanel"
            XDeltaMissingPanel.Size = New System.Drawing.Size(900, 400)
            XDeltaMissingPanel.TabIndex = 1
            XDeltaMissingPanel.Visible = False
            ' 
            ' XDeltaMissingLayout
            ' 
            XDeltaMissingLayout.ColumnCount = 1
            XDeltaMissingLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F))
            XDeltaMissingLayout.Controls.Add(XDeltaMissingTitleLabel, 0, 0)
            XDeltaMissingLayout.Controls.Add(XDeltaMissingInfoLabel, 0, 1)
            XDeltaMissingLayout.Controls.Add(XDeltaMissingButtonPanel, 0, 2)
            XDeltaMissingLayout.Dock = System.Windows.Forms.DockStyle.Fill
            XDeltaMissingLayout.Location = New System.Drawing.Point(0, 0)
            XDeltaMissingLayout.Name = "XDeltaMissingLayout"
            XDeltaMissingLayout.Padding = New System.Windows.Forms.Padding(24)
            XDeltaMissingLayout.RowCount = 3
            XDeltaMissingLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            XDeltaMissingLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            XDeltaMissingLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            XDeltaMissingLayout.Size = New System.Drawing.Size(900, 400)
            XDeltaMissingLayout.TabIndex = 0
            ' 
            ' XDeltaMissingTitleLabel
            ' 
            XDeltaMissingTitleLabel.AutoSize = True
            XDeltaMissingTitleLabel.Font = New System.Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
            XDeltaMissingTitleLabel.Location = New System.Drawing.Point(27, 24)
            XDeltaMissingTitleLabel.Name = "XDeltaMissingTitleLabel"
            XDeltaMissingTitleLabel.Size = New System.Drawing.Size(163, 19)
            XDeltaMissingTitleLabel.TabIndex = 0
            XDeltaMissingTitleLabel.Text = "xdelta3.exe is required"
            ' 
            ' XDeltaMissingInfoLabel
            ' 
            XDeltaMissingInfoLabel.AutoSize = True
            XDeltaMissingInfoLabel.Location = New System.Drawing.Point(27, 43)
            XDeltaMissingInfoLabel.MaximumSize = New System.Drawing.Size(780, 0)
            XDeltaMissingInfoLabel.Name = "XDeltaMissingInfoLabel"
            XDeltaMissingInfoLabel.Size = New System.Drawing.Size(512, 30)
            XDeltaMissingInfoLabel.TabIndex = 1
            XDeltaMissingInfoLabel.Text = "DeltaPatch needs xdelta3.exe to create and apply patches." & vbCrLf & "To build from source, install MSYS2 (MinGW64) plus autoconf, automake, libtool, make, and git."
            ' 
            ' XDeltaMissingButtonPanel
            ' 
            XDeltaMissingButtonPanel.AutoSize = True
            XDeltaMissingButtonPanel.Controls.Add(BrowseXDeltaButton)
            XDeltaMissingButtonPanel.Controls.Add(BuildXDeltaButton)
            XDeltaMissingButtonPanel.Dock = System.Windows.Forms.DockStyle.Fill
            XDeltaMissingButtonPanel.Location = New System.Drawing.Point(27, 76)
            XDeltaMissingButtonPanel.Name = "XDeltaMissingButtonPanel"
            XDeltaMissingButtonPanel.Size = New System.Drawing.Size(846, 297)
            XDeltaMissingButtonPanel.TabIndex = 2
            XDeltaMissingButtonPanel.WrapContents = False
            ' 
            ' BrowseXDeltaButton
            ' 
            BrowseXDeltaButton.Location = New System.Drawing.Point(3, 3)
            BrowseXDeltaButton.Name = "BrowseXDeltaButton"
            BrowseXDeltaButton.Size = New System.Drawing.Size(146, 29)
            BrowseXDeltaButton.TabIndex = 0
            BrowseXDeltaButton.Text = "Browse for xdelta3.exe"
            BrowseXDeltaButton.UseVisualStyleBackColor = True
            ' 
            ' BuildXDeltaButton
            ' 
            BuildXDeltaButton.Location = New System.Drawing.Point(155, 3)
            BuildXDeltaButton.Name = "BuildXDeltaButton"
            BuildXDeltaButton.Size = New System.Drawing.Size(146, 29)
            BuildXDeltaButton.TabIndex = 1
            BuildXDeltaButton.Text = "Build from source"
            BuildXDeltaButton.UseVisualStyleBackColor = True
            ' 
            ' MainTabs
            ' 
            MainTabs.Controls.Add(CreateTab)
            MainTabs.Controls.Add(ApplyTab)
            MainTabs.Dock = System.Windows.Forms.DockStyle.Fill
            MainTabs.Location = New System.Drawing.Point(0, 0)
            MainTabs.Name = "MainTabs"
            MainTabs.SelectedIndex = 0
            MainTabs.Size = New System.Drawing.Size(900, 400)
            MainTabs.TabIndex = 0
            ' 
            ' CreateTab
            ' 
            CreateTab.Controls.Add(CreateLayout)
            CreateTab.Location = New System.Drawing.Point(4, 24)
            CreateTab.Name = "CreateTab"
            CreateTab.Padding = New System.Windows.Forms.Padding(3)
            CreateTab.Size = New System.Drawing.Size(892, 372)
            CreateTab.TabIndex = 0
            CreateTab.Text = "Create Patch"
            CreateTab.UseVisualStyleBackColor = True
            ' 
            ' CreateLayout
            ' 
            CreateLayout.ColumnCount = 3
            CreateLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F))
            CreateLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F))
            CreateLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F))
            CreateLayout.Controls.Add(CreateModePanel, 0, 0)
            CreateLayout.Controls.Add(CreateOldLabel, 0, 1)
            CreateLayout.Controls.Add(CreateOldTextBox, 1, 1)
            CreateLayout.Controls.Add(CreateOldBrowseButton, 2, 1)
            CreateLayout.Controls.Add(CreateNewLabel, 0, 2)
            CreateLayout.Controls.Add(CreateNewTextBox, 1, 2)
            CreateLayout.Controls.Add(CreateNewBrowseButton, 2, 2)
            CreateLayout.Controls.Add(CreateOutputLabel, 0, 3)
            CreateLayout.Controls.Add(CreateOutputTextBox, 1, 3)
            CreateLayout.Controls.Add(CreateOutputBrowseButton, 2, 3)
            CreateLayout.Controls.Add(CreateAppIdLabel, 0, 4)
            CreateLayout.Controls.Add(CreateAppIdTextBox, 1, 4)
            CreateLayout.Controls.Add(CreateOldVersionLabel, 0, 5)
            CreateLayout.Controls.Add(CreateOldVersionTextBox, 1, 5)
            CreateLayout.Controls.Add(CreateNewVersionLabel, 0, 6)
            CreateLayout.Controls.Add(CreateNewVersionTextBox, 1, 6)
            CreateLayout.Controls.Add(CreateSignCheckBox, 0, 7)
            CreateLayout.Controls.Add(CreateSigningKeyLabel, 0, 8)
            CreateLayout.Controls.Add(CreateSigningKeyTextBox, 1, 8)
            CreateLayout.Controls.Add(CreateSigningKeyBrowseButton, 2, 8)
            CreateLayout.Controls.Add(CreateSigningPasswordLabel, 0, 9)
            CreateLayout.Controls.Add(CreateSigningPasswordTextBox, 1, 9)
            CreateLayout.Controls.Add(CreateActionPanel, 0, 10)
            CreateLayout.Dock = System.Windows.Forms.DockStyle.Fill
            CreateLayout.Location = New System.Drawing.Point(3, 3)
            CreateLayout.Name = "CreateLayout"
            CreateLayout.Padding = New System.Windows.Forms.Padding(12)
            CreateLayout.RowCount = 11
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            CreateLayout.Size = New System.Drawing.Size(886, 366)
            CreateLayout.TabIndex = 0
            ' 
            ' CreateModePanel
            ' 
            CreateModePanel.AutoSize = True
            CreateLayout.SetColumnSpan(CreateModePanel, 3)
            CreateModePanel.Controls.Add(CreateModeLabel)
            CreateModePanel.Controls.Add(CreateFileRadio)
            CreateModePanel.Controls.Add(CreateFolderRadio)
            CreateModePanel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateModePanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
            CreateModePanel.Location = New System.Drawing.Point(15, 15)
            CreateModePanel.Name = "CreateModePanel"
            CreateModePanel.Size = New System.Drawing.Size(856, 29)
            CreateModePanel.TabIndex = 0
            CreateModePanel.WrapContents = False
            ' 
            ' CreateModeLabel
            ' 
            CreateModeLabel.AutoSize = True
            CreateModeLabel.Location = New System.Drawing.Point(3, 6)
            CreateModeLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 0)
            CreateModeLabel.Name = "CreateModeLabel"
            CreateModeLabel.Size = New System.Drawing.Size(43, 15)
            CreateModeLabel.TabIndex = 0
            CreateModeLabel.Text = "Mode:"
            ' 
            ' CreateFileRadio
            ' 
            CreateFileRadio.AutoSize = True
            CreateFileRadio.Checked = True
            CreateFileRadio.Location = New System.Drawing.Point(57, 4)
            CreateFileRadio.Name = "CreateFileRadio"
            CreateFileRadio.Size = New System.Drawing.Size(43, 19)
            CreateFileRadio.TabIndex = 1
            CreateFileRadio.TabStop = True
            CreateFileRadio.Text = "File"
            CreateFileRadio.UseVisualStyleBackColor = True
            ' 
            ' CreateFolderRadio
            ' 
            CreateFolderRadio.AutoSize = True
            CreateFolderRadio.Location = New System.Drawing.Point(106, 4)
            CreateFolderRadio.Name = "CreateFolderRadio"
            CreateFolderRadio.Size = New System.Drawing.Size(58, 19)
            CreateFolderRadio.TabIndex = 2
            CreateFolderRadio.Text = "Folder"
            CreateFolderRadio.UseVisualStyleBackColor = True
            ' 
            ' CreateOldLabel
            ' 
            CreateOldLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOldLabel.Location = New System.Drawing.Point(15, 44)
            CreateOldLabel.Name = "CreateOldLabel"
            CreateOldLabel.Size = New System.Drawing.Size(154, 29)
            CreateOldLabel.TabIndex = 1
            CreateOldLabel.Text = "Old file"
            CreateOldLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateOldTextBox
            ' 
            CreateOldTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOldTextBox.Location = New System.Drawing.Point(175, 47)
            CreateOldTextBox.Name = "CreateOldTextBox"
            CreateOldTextBox.Size = New System.Drawing.Size(576, 23)
            CreateOldTextBox.TabIndex = 2
            ' 
            ' CreateOldBrowseButton
            ' 
            CreateOldBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOldBrowseButton.Location = New System.Drawing.Point(757, 47)
            CreateOldBrowseButton.Name = "CreateOldBrowseButton"
            CreateOldBrowseButton.Size = New System.Drawing.Size(114, 23)
            CreateOldBrowseButton.TabIndex = 3
            CreateOldBrowseButton.Text = "Browse..."
            CreateOldBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' CreateNewLabel
            ' 
            CreateNewLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateNewLabel.Location = New System.Drawing.Point(15, 73)
            CreateNewLabel.Name = "CreateNewLabel"
            CreateNewLabel.Size = New System.Drawing.Size(154, 29)
            CreateNewLabel.TabIndex = 4
            CreateNewLabel.Text = "New file"
            CreateNewLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateNewTextBox
            ' 
            CreateNewTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateNewTextBox.Location = New System.Drawing.Point(175, 76)
            CreateNewTextBox.Name = "CreateNewTextBox"
            CreateNewTextBox.Size = New System.Drawing.Size(576, 23)
            CreateNewTextBox.TabIndex = 5
            ' 
            ' CreateNewBrowseButton
            ' 
            CreateNewBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            CreateNewBrowseButton.Location = New System.Drawing.Point(757, 76)
            CreateNewBrowseButton.Name = "CreateNewBrowseButton"
            CreateNewBrowseButton.Size = New System.Drawing.Size(114, 23)
            CreateNewBrowseButton.TabIndex = 6
            CreateNewBrowseButton.Text = "Browse..."
            CreateNewBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' CreateOutputLabel
            ' 
            CreateOutputLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOutputLabel.Location = New System.Drawing.Point(15, 102)
            CreateOutputLabel.Name = "CreateOutputLabel"
            CreateOutputLabel.Size = New System.Drawing.Size(154, 29)
            CreateOutputLabel.TabIndex = 7
            CreateOutputLabel.Text = "Output patch"
            CreateOutputLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateOutputTextBox
            ' 
            CreateOutputTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOutputTextBox.Location = New System.Drawing.Point(175, 105)
            CreateOutputTextBox.Name = "CreateOutputTextBox"
            CreateOutputTextBox.Size = New System.Drawing.Size(576, 23)
            CreateOutputTextBox.TabIndex = 8
            ' 
            ' CreateOutputBrowseButton
            ' 
            CreateOutputBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOutputBrowseButton.Location = New System.Drawing.Point(757, 105)
            CreateOutputBrowseButton.Name = "CreateOutputBrowseButton"
            CreateOutputBrowseButton.Size = New System.Drawing.Size(114, 23)
            CreateOutputBrowseButton.TabIndex = 9
            CreateOutputBrowseButton.Text = "Browse..."
            CreateOutputBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' CreateAppIdLabel
            ' 
            CreateAppIdLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateAppIdLabel.Location = New System.Drawing.Point(15, 131)
            CreateAppIdLabel.Name = "CreateAppIdLabel"
            CreateAppIdLabel.Size = New System.Drawing.Size(154, 29)
            CreateAppIdLabel.TabIndex = 10
            CreateAppIdLabel.Text = "App Id"
            CreateAppIdLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateAppIdTextBox
            ' 
            CreateAppIdTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateAppIdTextBox.Location = New System.Drawing.Point(175, 134)
            CreateAppIdTextBox.Name = "CreateAppIdTextBox"
            CreateAppIdTextBox.Size = New System.Drawing.Size(576, 23)
            CreateAppIdTextBox.TabIndex = 11
            ' 
            ' CreateOldVersionLabel
            ' 
            CreateOldVersionLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOldVersionLabel.Location = New System.Drawing.Point(15, 160)
            CreateOldVersionLabel.Name = "CreateOldVersionLabel"
            CreateOldVersionLabel.Size = New System.Drawing.Size(154, 29)
            CreateOldVersionLabel.TabIndex = 12
            CreateOldVersionLabel.Text = "Old version"
            CreateOldVersionLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateOldVersionTextBox
            ' 
            CreateOldVersionTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateOldVersionTextBox.Location = New System.Drawing.Point(175, 163)
            CreateOldVersionTextBox.Name = "CreateOldVersionTextBox"
            CreateOldVersionTextBox.Size = New System.Drawing.Size(576, 23)
            CreateOldVersionTextBox.TabIndex = 13
            ' 
            ' CreateNewVersionLabel
            ' 
            CreateNewVersionLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateNewVersionLabel.Location = New System.Drawing.Point(15, 189)
            CreateNewVersionLabel.Name = "CreateNewVersionLabel"
            CreateNewVersionLabel.Size = New System.Drawing.Size(154, 29)
            CreateNewVersionLabel.TabIndex = 14
            CreateNewVersionLabel.Text = "New version"
            CreateNewVersionLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateNewVersionTextBox
            ' 
            CreateNewVersionTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateNewVersionTextBox.Location = New System.Drawing.Point(175, 192)
            CreateNewVersionTextBox.Name = "CreateNewVersionTextBox"
            CreateNewVersionTextBox.Size = New System.Drawing.Size(576, 23)
            CreateNewVersionTextBox.TabIndex = 15
            ' 
            ' CreateSignCheckBox
            ' 
            CreateSignCheckBox.AutoSize = True
            CreateLayout.SetColumnSpan(CreateSignCheckBox, 3)
            CreateSignCheckBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSignCheckBox.Location = New System.Drawing.Point(15, 221)
            CreateSignCheckBox.Name = "CreateSignCheckBox"
            CreateSignCheckBox.Size = New System.Drawing.Size(856, 19)
            CreateSignCheckBox.TabIndex = 16
            CreateSignCheckBox.Text = "Sign patch"
            CreateSignCheckBox.UseVisualStyleBackColor = True
            ' 
            ' CreateSigningKeyLabel
            ' 
            CreateSigningKeyLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSigningKeyLabel.Location = New System.Drawing.Point(15, 240)
            CreateSigningKeyLabel.Name = "CreateSigningKeyLabel"
            CreateSigningKeyLabel.Size = New System.Drawing.Size(154, 29)
            CreateSigningKeyLabel.TabIndex = 17
            CreateSigningKeyLabel.Text = "Signing key"
            CreateSigningKeyLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateSigningKeyTextBox
            ' 
            CreateSigningKeyTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSigningKeyTextBox.Location = New System.Drawing.Point(175, 243)
            CreateSigningKeyTextBox.Name = "CreateSigningKeyTextBox"
            CreateSigningKeyTextBox.Size = New System.Drawing.Size(576, 23)
            CreateSigningKeyTextBox.TabIndex = 18
            ' 
            ' CreateSigningKeyBrowseButton
            ' 
            CreateSigningKeyBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSigningKeyBrowseButton.Location = New System.Drawing.Point(757, 243)
            CreateSigningKeyBrowseButton.Name = "CreateSigningKeyBrowseButton"
            CreateSigningKeyBrowseButton.Size = New System.Drawing.Size(114, 23)
            CreateSigningKeyBrowseButton.TabIndex = 19
            CreateSigningKeyBrowseButton.Text = "Browse..."
            CreateSigningKeyBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' CreateSigningPasswordLabel
            ' 
            CreateSigningPasswordLabel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSigningPasswordLabel.Location = New System.Drawing.Point(15, 269)
            CreateSigningPasswordLabel.Name = "CreateSigningPasswordLabel"
            CreateSigningPasswordLabel.Size = New System.Drawing.Size(154, 29)
            CreateSigningPasswordLabel.TabIndex = 20
            CreateSigningPasswordLabel.Text = "Key password"
            CreateSigningPasswordLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' CreateSigningPasswordTextBox
            ' 
            CreateSigningPasswordTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            CreateSigningPasswordTextBox.Location = New System.Drawing.Point(175, 272)
            CreateSigningPasswordTextBox.Name = "CreateSigningPasswordTextBox"
            CreateSigningPasswordTextBox.Size = New System.Drawing.Size(576, 23)
            CreateSigningPasswordTextBox.TabIndex = 21
            CreateSigningPasswordTextBox.UseSystemPasswordChar = True
            ' 
            ' CreateActionPanel
            ' 
            CreateActionPanel.AutoSize = True
            CreateLayout.SetColumnSpan(CreateActionPanel, 3)
            CreateActionPanel.Controls.Add(CreatePatchButton)
            CreateActionPanel.Dock = System.Windows.Forms.DockStyle.Fill
            CreateActionPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            CreateActionPanel.Location = New System.Drawing.Point(15, 301)
            CreateActionPanel.Name = "CreateActionPanel"
            CreateActionPanel.Size = New System.Drawing.Size(856, 50)
            CreateActionPanel.TabIndex = 22
            CreateActionPanel.WrapContents = False
            ' 
            ' CreatePatchButton
            ' 
            CreatePatchButton.Location = New System.Drawing.Point(735, 3)
            CreatePatchButton.Name = "CreatePatchButton"
            CreatePatchButton.Size = New System.Drawing.Size(118, 29)
            CreatePatchButton.TabIndex = 0
            CreatePatchButton.Text = "Create Patch"
            CreatePatchButton.UseVisualStyleBackColor = True
            ' 
            ' ApplyTab
            ' 
            ApplyTab.Controls.Add(ApplyLayout)
            ApplyTab.Location = New System.Drawing.Point(4, 24)
            ApplyTab.Name = "ApplyTab"
            ApplyTab.Padding = New System.Windows.Forms.Padding(3)
            ApplyTab.Size = New System.Drawing.Size(892, 372)
            ApplyTab.TabIndex = 1
            ApplyTab.Text = "Apply Patch"
            ApplyTab.UseVisualStyleBackColor = True
            ' 
            ' ApplyLayout
            ' 
            ApplyLayout.ColumnCount = 3
            ApplyLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F))
            ApplyLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F))
            ApplyLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F))
            ApplyLayout.Controls.Add(ApplyModePanel, 0, 0)
            ApplyLayout.Controls.Add(ApplyInstalledLabel, 0, 1)
            ApplyLayout.Controls.Add(ApplyInstalledTextBox, 1, 1)
            ApplyLayout.Controls.Add(ApplyInstalledBrowseButton, 2, 1)
            ApplyLayout.Controls.Add(ApplyPatchLabel, 0, 2)
            ApplyLayout.Controls.Add(ApplyPatchTextBox, 1, 2)
            ApplyLayout.Controls.Add(ApplyPatchBrowseButton, 2, 2)
            ApplyLayout.Controls.Add(ApplyVerifySignatureCheckBox, 0, 3)
            ApplyLayout.Controls.Add(ApplyPublicKeyLabel, 0, 4)
            ApplyLayout.Controls.Add(ApplyPublicKeyTextBox, 1, 4)
            ApplyLayout.Controls.Add(ApplyPublicKeyBrowseButton, 2, 4)
            ApplyLayout.Controls.Add(ApplyDryRunCheckBox, 0, 5)
            ApplyLayout.Controls.Add(ApplyAllowRebootCheckBox, 0, 6)
            ApplyLayout.Controls.Add(ApplyActionPanel, 0, 7)
            ApplyLayout.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyLayout.Location = New System.Drawing.Point(3, 3)
            ApplyLayout.Name = "ApplyLayout"
            ApplyLayout.Padding = New System.Windows.Forms.Padding(12)
            ApplyLayout.RowCount = 8
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            ApplyLayout.Size = New System.Drawing.Size(886, 366)
            ApplyLayout.TabIndex = 0
            ' 
            ' ApplyModePanel
            ' 
            ApplyModePanel.AutoSize = True
            ApplyLayout.SetColumnSpan(ApplyModePanel, 3)
            ApplyModePanel.Controls.Add(ApplyModeLabel)
            ApplyModePanel.Controls.Add(ApplyFileRadio)
            ApplyModePanel.Controls.Add(ApplyFolderRadio)
            ApplyModePanel.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyModePanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight
            ApplyModePanel.Location = New System.Drawing.Point(15, 15)
            ApplyModePanel.Name = "ApplyModePanel"
            ApplyModePanel.Size = New System.Drawing.Size(856, 29)
            ApplyModePanel.TabIndex = 0
            ApplyModePanel.WrapContents = False
            ' 
            ' ApplyModeLabel
            ' 
            ApplyModeLabel.AutoSize = True
            ApplyModeLabel.Location = New System.Drawing.Point(3, 6)
            ApplyModeLabel.Margin = New System.Windows.Forms.Padding(3, 6, 8, 0)
            ApplyModeLabel.Name = "ApplyModeLabel"
            ApplyModeLabel.Size = New System.Drawing.Size(43, 15)
            ApplyModeLabel.TabIndex = 0
            ApplyModeLabel.Text = "Mode:"
            ' 
            ' ApplyFileRadio
            ' 
            ApplyFileRadio.AutoSize = True
            ApplyFileRadio.Checked = True
            ApplyFileRadio.Location = New System.Drawing.Point(57, 4)
            ApplyFileRadio.Name = "ApplyFileRadio"
            ApplyFileRadio.Size = New System.Drawing.Size(43, 19)
            ApplyFileRadio.TabIndex = 1
            ApplyFileRadio.TabStop = True
            ApplyFileRadio.Text = "File"
            ApplyFileRadio.UseVisualStyleBackColor = True
            ' 
            ' ApplyFolderRadio
            ' 
            ApplyFolderRadio.AutoSize = True
            ApplyFolderRadio.Location = New System.Drawing.Point(106, 4)
            ApplyFolderRadio.Name = "ApplyFolderRadio"
            ApplyFolderRadio.Size = New System.Drawing.Size(58, 19)
            ApplyFolderRadio.TabIndex = 2
            ApplyFolderRadio.Text = "Folder"
            ApplyFolderRadio.UseVisualStyleBackColor = True
            ' 
            ' ApplyInstalledLabel
            ' 
            ApplyInstalledLabel.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyInstalledLabel.Location = New System.Drawing.Point(15, 44)
            ApplyInstalledLabel.Name = "ApplyInstalledLabel"
            ApplyInstalledLabel.Size = New System.Drawing.Size(154, 29)
            ApplyInstalledLabel.TabIndex = 1
            ApplyInstalledLabel.Text = "Installed file"
            ApplyInstalledLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' ApplyInstalledTextBox
            ' 
            ApplyInstalledTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyInstalledTextBox.Location = New System.Drawing.Point(175, 47)
            ApplyInstalledTextBox.Name = "ApplyInstalledTextBox"
            ApplyInstalledTextBox.Size = New System.Drawing.Size(576, 23)
            ApplyInstalledTextBox.TabIndex = 2
            ' 
            ' ApplyInstalledBrowseButton
            ' 
            ApplyInstalledBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyInstalledBrowseButton.Location = New System.Drawing.Point(757, 47)
            ApplyInstalledBrowseButton.Name = "ApplyInstalledBrowseButton"
            ApplyInstalledBrowseButton.Size = New System.Drawing.Size(114, 23)
            ApplyInstalledBrowseButton.TabIndex = 3
            ApplyInstalledBrowseButton.Text = "Browse..."
            ApplyInstalledBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' ApplyPatchLabel
            ' 
            ApplyPatchLabel.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPatchLabel.Location = New System.Drawing.Point(15, 73)
            ApplyPatchLabel.Name = "ApplyPatchLabel"
            ApplyPatchLabel.Size = New System.Drawing.Size(154, 29)
            ApplyPatchLabel.TabIndex = 4
            ApplyPatchLabel.Text = "Patch file"
            ApplyPatchLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' ApplyPatchTextBox
            ' 
            ApplyPatchTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPatchTextBox.Location = New System.Drawing.Point(175, 76)
            ApplyPatchTextBox.Name = "ApplyPatchTextBox"
            ApplyPatchTextBox.Size = New System.Drawing.Size(576, 23)
            ApplyPatchTextBox.TabIndex = 5
            ' 
            ' ApplyPatchBrowseButton
            ' 
            ApplyPatchBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPatchBrowseButton.Location = New System.Drawing.Point(757, 76)
            ApplyPatchBrowseButton.Name = "ApplyPatchBrowseButton"
            ApplyPatchBrowseButton.Size = New System.Drawing.Size(114, 23)
            ApplyPatchBrowseButton.TabIndex = 6
            ApplyPatchBrowseButton.Text = "Browse..."
            ApplyPatchBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' ApplyVerifySignatureCheckBox
            ' 
            ApplyVerifySignatureCheckBox.AutoSize = True
            ApplyLayout.SetColumnSpan(ApplyVerifySignatureCheckBox, 3)
            ApplyVerifySignatureCheckBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyVerifySignatureCheckBox.Location = New System.Drawing.Point(15, 105)
            ApplyVerifySignatureCheckBox.Name = "ApplyVerifySignatureCheckBox"
            ApplyVerifySignatureCheckBox.Size = New System.Drawing.Size(856, 19)
            ApplyVerifySignatureCheckBox.TabIndex = 7
            ApplyVerifySignatureCheckBox.Text = "Verify signature"
            ApplyVerifySignatureCheckBox.UseVisualStyleBackColor = True
            ' 
            ' ApplyPublicKeyLabel
            ' 
            ApplyPublicKeyLabel.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPublicKeyLabel.Location = New System.Drawing.Point(15, 124)
            ApplyPublicKeyLabel.Name = "ApplyPublicKeyLabel"
            ApplyPublicKeyLabel.Size = New System.Drawing.Size(154, 29)
            ApplyPublicKeyLabel.TabIndex = 8
            ApplyPublicKeyLabel.Text = "Public key"
            ApplyPublicKeyLabel.TextAlign = Drawing.ContentAlignment.MiddleLeft
            ' 
            ' ApplyPublicKeyTextBox
            ' 
            ApplyPublicKeyTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPublicKeyTextBox.Location = New System.Drawing.Point(175, 127)
            ApplyPublicKeyTextBox.Name = "ApplyPublicKeyTextBox"
            ApplyPublicKeyTextBox.Size = New System.Drawing.Size(576, 23)
            ApplyPublicKeyTextBox.TabIndex = 9
            ' 
            ' ApplyPublicKeyBrowseButton
            ' 
            ApplyPublicKeyBrowseButton.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyPublicKeyBrowseButton.Location = New System.Drawing.Point(757, 127)
            ApplyPublicKeyBrowseButton.Name = "ApplyPublicKeyBrowseButton"
            ApplyPublicKeyBrowseButton.Size = New System.Drawing.Size(114, 23)
            ApplyPublicKeyBrowseButton.TabIndex = 10
            ApplyPublicKeyBrowseButton.Text = "Browse..."
            ApplyPublicKeyBrowseButton.UseVisualStyleBackColor = True
            ' 
            ' ApplyDryRunCheckBox
            ' 
            ApplyDryRunCheckBox.AutoSize = True
            ApplyLayout.SetColumnSpan(ApplyDryRunCheckBox, 3)
            ApplyDryRunCheckBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyDryRunCheckBox.Location = New System.Drawing.Point(15, 156)
            ApplyDryRunCheckBox.Name = "ApplyDryRunCheckBox"
            ApplyDryRunCheckBox.Size = New System.Drawing.Size(856, 19)
            ApplyDryRunCheckBox.TabIndex = 11
            ApplyDryRunCheckBox.Text = "Dry run (no changes)"
            ApplyDryRunCheckBox.UseVisualStyleBackColor = True
            ' 
            ' ApplyAllowRebootCheckBox
            ' 
            ApplyAllowRebootCheckBox.AutoSize = True
            ApplyAllowRebootCheckBox.Checked = True
            ApplyAllowRebootCheckBox.CheckState = System.Windows.Forms.CheckState.Checked
            ApplyLayout.SetColumnSpan(ApplyAllowRebootCheckBox, 3)
            ApplyAllowRebootCheckBox.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyAllowRebootCheckBox.Location = New System.Drawing.Point(15, 181)
            ApplyAllowRebootCheckBox.Name = "ApplyAllowRebootCheckBox"
            ApplyAllowRebootCheckBox.Size = New System.Drawing.Size(856, 19)
            ApplyAllowRebootCheckBox.TabIndex = 12
            ApplyAllowRebootCheckBox.Text = "Allow reboot scheduling if files are in use"
            ApplyAllowRebootCheckBox.UseVisualStyleBackColor = True
            ' 
            ' ApplyActionPanel
            ' 
            ApplyActionPanel.AutoSize = True
            ApplyLayout.SetColumnSpan(ApplyActionPanel, 3)
            ApplyActionPanel.Controls.Add(ApplyPatchButton)
            ApplyActionPanel.Dock = System.Windows.Forms.DockStyle.Fill
            ApplyActionPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            ApplyActionPanel.Location = New System.Drawing.Point(15, 206)
            ApplyActionPanel.Name = "ApplyActionPanel"
            ApplyActionPanel.Size = New System.Drawing.Size(856, 147)
            ApplyActionPanel.TabIndex = 13
            ApplyActionPanel.WrapContents = False
            ' 
            ' ApplyPatchButton
            ' 
            ApplyPatchButton.Location = New System.Drawing.Point(736, 3)
            ApplyPatchButton.Name = "ApplyPatchButton"
            ApplyPatchButton.Size = New System.Drawing.Size(117, 29)
            ApplyPatchButton.TabIndex = 0
            ApplyPatchButton.Text = "Apply Patch"
            ApplyPatchButton.UseVisualStyleBackColor = True
            ' 
            ' EventLogGroupBox
            ' 
            EventLogGroupBox.Controls.Add(EventLogLayout)
            EventLogGroupBox.Dock = System.Windows.Forms.DockStyle.Fill
            EventLogGroupBox.Location = New System.Drawing.Point(0, 0)
            EventLogGroupBox.Name = "EventLogGroupBox"
            EventLogGroupBox.Padding = New System.Windows.Forms.Padding(12)
            EventLogGroupBox.Size = New System.Drawing.Size(900, 174)
            EventLogGroupBox.TabIndex = 0
            EventLogGroupBox.TabStop = False
            EventLogGroupBox.Text = "Event Log"
            ' 
            ' EventLogLayout
            ' 
            EventLogLayout.ColumnCount = 1
            EventLogLayout.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F))
            EventLogLayout.Controls.Add(EventLogActionPanel, 0, 0)
            EventLogLayout.Controls.Add(EventLogTextBox, 0, 1)
            EventLogLayout.Dock = System.Windows.Forms.DockStyle.Fill
            EventLogLayout.Location = New System.Drawing.Point(12, 28)
            EventLogLayout.Name = "EventLogLayout"
            EventLogLayout.RowCount = 2
            EventLogLayout.RowStyles.Add(New System.Windows.Forms.RowStyle())
            EventLogLayout.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F))
            EventLogLayout.Size = New System.Drawing.Size(876, 134)
            EventLogLayout.TabIndex = 0
            ' 
            ' EventLogActionPanel
            ' 
            EventLogActionPanel.AutoSize = True
            EventLogActionPanel.Controls.Add(ClearLogButton)
            EventLogActionPanel.Controls.Add(ExportLogButton)
            EventLogActionPanel.Controls.Add(ExportHistoryButton)
            EventLogActionPanel.Controls.Add(DarkThemeCheckBox)
            EventLogActionPanel.Dock = System.Windows.Forms.DockStyle.Fill
            EventLogActionPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft
            EventLogActionPanel.Location = New System.Drawing.Point(3, 3)
            EventLogActionPanel.Name = "EventLogActionPanel"
            EventLogActionPanel.Size = New System.Drawing.Size(870, 35)
            EventLogActionPanel.TabIndex = 0
            EventLogActionPanel.WrapContents = False
            ' 
            ' ClearLogButton
            ' 
            ClearLogButton.Location = New System.Drawing.Point(785, 3)
            ClearLogButton.Name = "ClearLogButton"
            ClearLogButton.Size = New System.Drawing.Size(82, 29)
            ClearLogButton.TabIndex = 0
            ClearLogButton.Text = "Clear"
            ClearLogButton.UseVisualStyleBackColor = True
            ' 
            ' ExportLogButton
            ' 
            ExportLogButton.Location = New System.Drawing.Point(691, 3)
            ExportLogButton.Name = "ExportLogButton"
            ExportLogButton.Size = New System.Drawing.Size(88, 29)
            ExportLogButton.TabIndex = 1
            ExportLogButton.Text = "Export log"
            ExportLogButton.UseVisualStyleBackColor = True
            ' 
            ' ExportHistoryButton
            ' 
            ExportHistoryButton.Location = New System.Drawing.Point(576, 3)
            ExportHistoryButton.Name = "ExportHistoryButton"
            ExportHistoryButton.Size = New System.Drawing.Size(109, 29)
            ExportHistoryButton.TabIndex = 2
            ExportHistoryButton.Text = "Export history"
            ExportHistoryButton.UseVisualStyleBackColor = True
            ' 
            ' DarkThemeCheckBox
            ' 
            DarkThemeCheckBox.AutoSize = True
            DarkThemeCheckBox.Location = New System.Drawing.Point(492, 7)
            DarkThemeCheckBox.Margin = New System.Windows.Forms.Padding(10, 7, 10, 3)
            DarkThemeCheckBox.Name = "DarkThemeCheckBox"
            DarkThemeCheckBox.Size = New System.Drawing.Size(88, 19)
            DarkThemeCheckBox.TabIndex = 3
            DarkThemeCheckBox.Text = "Dark theme"
            DarkThemeCheckBox.UseVisualStyleBackColor = True
            ' 
            ' EventLogTextBox
            ' 
            EventLogTextBox.BackColor = Drawing.SystemColors.Window
            EventLogTextBox.Dock = System.Windows.Forms.DockStyle.Fill
            EventLogTextBox.Location = New System.Drawing.Point(3, 44)
            EventLogTextBox.Multiline = True
            EventLogTextBox.Name = "EventLogTextBox"
            EventLogTextBox.ReadOnly = True
            EventLogTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            EventLogTextBox.Size = New System.Drawing.Size(870, 87)
            EventLogTextBox.TabIndex = 1
            EventLogTextBox.WordWrap = False
            ' 
            ' StatusStrip
            ' 
            StatusStrip.Items.AddRange(New System.Windows.Forms.ToolStripItem() {StatusLabel, StatusSpacer, ProgressBar})
            StatusStrip.Location = New System.Drawing.Point(0, 578)
            StatusStrip.Name = "StatusStrip"
            StatusStrip.Size = New System.Drawing.Size(900, 22)
            StatusStrip.TabIndex = 1
            StatusStrip.Text = "StatusStrip"
            ' 
            ' StatusLabel
            ' 
            StatusLabel.Name = "StatusLabel"
            StatusLabel.Size = New System.Drawing.Size(39, 17)
            StatusLabel.Text = "Ready"
            ' 
            ' StatusSpacer
            ' 
            StatusSpacer.Name = "StatusSpacer"
            StatusSpacer.Size = New System.Drawing.Size(664, 17)
            StatusSpacer.Spring = True
            ' 
            ' ProgressBar
            ' 
            ProgressBar.Name = "ProgressBar"
            ProgressBar.Size = New System.Drawing.Size(180, 16)
            ' 
            ' MainForm
            ' 
            AutoScaleDimensions = New System.Drawing.SizeF(7F, 15F)
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
            ClientSize = New System.Drawing.Size(900, 600)
            Controls.Add(MainSplit)
            Controls.Add(StatusStrip)
            Icon = CType(resources.GetObject("$this.Icon"), Drawing.Icon)
            MinimumSize = New System.Drawing.Size(760, 540)
            Name = "MainForm"
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Text = "DeltaPatch"
            MainSplit.Panel1.ResumeLayout(False)
            MainSplit.Panel2.ResumeLayout(False)
            CType(MainSplit, ComponentModel.ISupportInitialize).EndInit()
            MainSplit.ResumeLayout(False)
            XDeltaMissingPanel.ResumeLayout(False)
            XDeltaMissingLayout.ResumeLayout(False)
            XDeltaMissingLayout.PerformLayout()
            XDeltaMissingButtonPanel.ResumeLayout(False)
            MainTabs.ResumeLayout(False)
            CreateTab.ResumeLayout(False)
            CreateLayout.ResumeLayout(False)
            CreateLayout.PerformLayout()
            CreateModePanel.ResumeLayout(False)
            CreateModePanel.PerformLayout()
            CreateActionPanel.ResumeLayout(False)
            ApplyTab.ResumeLayout(False)
            ApplyLayout.ResumeLayout(False)
            ApplyLayout.PerformLayout()
            ApplyModePanel.ResumeLayout(False)
            ApplyModePanel.PerformLayout()
            ApplyActionPanel.ResumeLayout(False)
            EventLogGroupBox.ResumeLayout(False)
            EventLogLayout.ResumeLayout(False)
            EventLogLayout.PerformLayout()
            EventLogActionPanel.ResumeLayout(False)
            StatusStrip.ResumeLayout(False)
            StatusStrip.PerformLayout()
            ResumeLayout(False)
            PerformLayout()

        End Sub

        Friend WithEvents MainSplit As System.Windows.Forms.SplitContainer
        Friend WithEvents MainTabs As System.Windows.Forms.TabControl
        Friend WithEvents XDeltaMissingPanel As System.Windows.Forms.Panel
        Friend WithEvents XDeltaMissingLayout As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents XDeltaMissingTitleLabel As System.Windows.Forms.Label
        Friend WithEvents XDeltaMissingInfoLabel As System.Windows.Forms.Label
        Friend WithEvents XDeltaMissingButtonPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents BrowseXDeltaButton As System.Windows.Forms.Button
        Friend WithEvents BuildXDeltaButton As System.Windows.Forms.Button
        Friend WithEvents CreateTab As System.Windows.Forms.TabPage
        Friend WithEvents ApplyTab As System.Windows.Forms.TabPage
        Friend WithEvents CreateLayout As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents CreateModePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents CreateModeLabel As System.Windows.Forms.Label
        Friend WithEvents CreateFileRadio As System.Windows.Forms.RadioButton
        Friend WithEvents CreateFolderRadio As System.Windows.Forms.RadioButton
        Friend WithEvents CreateOldLabel As System.Windows.Forms.Label
        Friend WithEvents CreateOldTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateOldBrowseButton As System.Windows.Forms.Button
        Friend WithEvents CreateNewLabel As System.Windows.Forms.Label
        Friend WithEvents CreateNewTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateNewBrowseButton As System.Windows.Forms.Button
        Friend WithEvents CreateOutputLabel As System.Windows.Forms.Label
        Friend WithEvents CreateOutputTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateOutputBrowseButton As System.Windows.Forms.Button
        Friend WithEvents CreateAppIdLabel As System.Windows.Forms.Label
        Friend WithEvents CreateAppIdTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateOldVersionLabel As System.Windows.Forms.Label
        Friend WithEvents CreateOldVersionTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateNewVersionLabel As System.Windows.Forms.Label
        Friend WithEvents CreateNewVersionTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateSignCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents CreateSigningKeyLabel As System.Windows.Forms.Label
        Friend WithEvents CreateSigningKeyTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateSigningKeyBrowseButton As System.Windows.Forms.Button
        Friend WithEvents CreateSigningPasswordLabel As System.Windows.Forms.Label
        Friend WithEvents CreateSigningPasswordTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents CreateActionPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents CreatePatchButton As System.Windows.Forms.Button
        Friend WithEvents ApplyLayout As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents ApplyModePanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents ApplyModeLabel As System.Windows.Forms.Label
        Friend WithEvents ApplyFileRadio As System.Windows.Forms.RadioButton
        Friend WithEvents ApplyFolderRadio As System.Windows.Forms.RadioButton
        Friend WithEvents ApplyInstalledLabel As System.Windows.Forms.Label
        Friend WithEvents ApplyInstalledTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents ApplyInstalledBrowseButton As System.Windows.Forms.Button
        Friend WithEvents ApplyPatchLabel As System.Windows.Forms.Label
        Friend WithEvents ApplyPatchTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents ApplyPatchBrowseButton As System.Windows.Forms.Button
        Friend WithEvents ApplyVerifySignatureCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents ApplyPublicKeyLabel As System.Windows.Forms.Label
        Friend WithEvents ApplyPublicKeyTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents ApplyPublicKeyBrowseButton As System.Windows.Forms.Button
        Friend WithEvents ApplyDryRunCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents ApplyAllowRebootCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents ApplyActionPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents ApplyPatchButton As System.Windows.Forms.Button
        Friend WithEvents EventLogGroupBox As DeltaPatch.App.ThemedGroupBox
        Friend WithEvents EventLogLayout As System.Windows.Forms.TableLayoutPanel
        Friend WithEvents EventLogActionPanel As System.Windows.Forms.FlowLayoutPanel
        Friend WithEvents ClearLogButton As System.Windows.Forms.Button
        Friend WithEvents ExportLogButton As System.Windows.Forms.Button
        Friend WithEvents ExportHistoryButton As System.Windows.Forms.Button
        Friend WithEvents DarkThemeCheckBox As System.Windows.Forms.CheckBox
        Friend WithEvents EventLogTextBox As DeltaPatch.App.ThemedTextBox
        Friend WithEvents StatusStrip As System.Windows.Forms.StatusStrip
        Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
        Friend WithEvents StatusSpacer As System.Windows.Forms.ToolStripStatusLabel
        Friend WithEvents ProgressBar As System.Windows.Forms.ToolStripProgressBar
    End Class
End Namespace
