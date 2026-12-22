Imports Winamp_Song_Sender.UserInterface

Namespace UserInterface

    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
    Partial Class Main
    Inherits System.Windows.Forms.Form

        'Form overrides dispose to clean up the component list.
        ''' <summary>Releases the component container and delegates cleanup to the base form.</summary>
        ''' <param name="disposing">Whether managed components should also be released.</param>
        <System.Diagnostics.DebuggerNonUserCode()> _
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            Try
                If disposing Then
                    Me.CloseCoverArt()
                    If components IsNot Nothing Then components.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        ''' <summary>Creates the form controls and restores their designer-defined properties.</summary>
        <System.Diagnostics.DebuggerStepThrough()> _
        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Dim ColorPack1 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack2 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack3 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorLinearGradient1 As gTrackBar.ColorLinearGradient = New gTrackBar.ColorLinearGradient()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Main))
            Dim ColorPack4 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack5 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack6 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorLinearGradient2 As gTrackBar.ColorLinearGradient = New gTrackBar.ColorLinearGradient()
            Dim ColorPack7 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack8 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorPack9 As gTrackBar.ColorPack = New gTrackBar.ColorPack()
            Dim ColorLinearGradient3 As gTrackBar.ColorLinearGradient = New gTrackBar.ColorLinearGradient()
            Me.ContextMenu_Monitor = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.MenuItem_Monitor_Explorer = New System.Windows.Forms.ToolStripMenuItem()
            Me.MenuItem_Monitor_ChangeDirectory = New System.Windows.Forms.ToolStripMenuItem()
            Me.MenuItem_Monitor_Copy = New System.Windows.Forms.ToolStripMenuItem()
            Me.MenuItem_Monitor_Delete = New System.Windows.Forms.ToolStripMenuItem()
            Me.MenuItem_Monitor_Clear = New System.Windows.Forms.ToolStripMenuItem()
            Me.ContextMenu_Sendto = New System.Windows.Forms.ContextMenuStrip(Me.components)
            Me.MenuItem_Sendto_Explorer = New System.Windows.Forms.ToolStripMenuItem()
            Me.MenuItem_Sendto_Delete = New System.Windows.Forms.ToolStripMenuItem()
            Me.VistaFolderBrowserDialog1 = New Ookii.Dialogs.WinForms.VistaFolderBrowserDialog()
            Me.ColorDialog1 = New System.Windows.Forms.ColorDialog()
            Me.TabPage_About = New Winamp_Song_Sender.Appearance.BufferedTabPage()
            Me.Label_About_Version = New System.Windows.Forms.Label()
            Me.Label_About_Copyrigth = New System.Windows.Forms.Label()
            Me.Label_About_Autor = New System.Windows.Forms.Label()
            Me.LinkLabel_WinAmp = New System.Windows.Forms.LinkLabel()
            Me.LinkLabel_GitHub = New System.Windows.Forms.LinkLabel()
            Me.PictureBox_About = New Winamp_Song_Sender.Appearance.ThemedPictureBox()
            Me.TabPage_Options = New Winamp_Song_Sender.Appearance.BufferedTabPage()
            Me.GroupBox_NotificationSounds = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.CheckBox_Play_Sound_Error = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_Play_Sound_Success = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.Label_Options_Volume = New System.Windows.Forms.Label()
            Me.TrackBar_Options_Volume = New Winamp_Song_Sender.Appearance.PlaybackTrackBar()
            Me.Label_Options_Volume_Indicator = New System.Windows.Forms.Label()
            Me.GroupBox_OptionsFile = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.CheckBox_Make_Dirs = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_Overwrite_Files = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.GroupBox_Hotkeys = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.ComboBox_Hotkey_AddSong = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.Label_Hotkey_AddSong = New System.Windows.Forms.Label()
            Me.Label_Hotkey_Next = New System.Windows.Forms.Label()
            Me.Label_Hotkey_Previous = New System.Windows.Forms.Label()
            Me.Label_Hotkey_Stop = New System.Windows.Forms.Label()
            Me.Label_Hotkey_Play = New System.Windows.Forms.Label()
            Me.ComboBox_Hotkey_Play = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.ComboBox_Hotkey_Stop = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.ComboBox_Hotkey_Previous = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.ComboBox_Hotkey_Next = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.ComboBox_Hotkey_Pause = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.Label_Hotkey_Pause = New System.Windows.Forms.Label()
            Me.GroupBox_OptionsOther = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.PictureBox_GridlineColor = New Winamp_Song_Sender.Appearance.ThemedPictureBox()
            Me.Label_GridlineColor = New System.Windows.Forms.Label()
            Me.CheckBox_HideGridLines = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_ShowCoverArt = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_SnapWindow = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_Save_Options = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.GroupBox_OptionsMonitor = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.CheckBox_AdvanceOnSeekEnd = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.Label_MonitorInterval_Value = New System.Windows.Forms.Label()
            Me.NumericUpDown_MonitorInterval = New Winamp_Song_Sender.Appearance.ThemedNumericUpDown()
            Me.Label_MonitorInterval_description = New System.Windows.Forms.Label()
            Me.Label_RecoverInterval_Value = New System.Windows.Forms.Label()
            Me.NumericUpDown_RecoverInterval = New Winamp_Song_Sender.Appearance.ThemedNumericUpDown()
            Me.Label_RecoverInterval_Description = New System.Windows.Forms.Label()
            Me.CheckBox_Focus_WinAmp = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_CloseWinAmp = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.CheckBox_Show_Description = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.Label_Theme = New System.Windows.Forms.Label()
            Me.Label_ControllerLayout = New System.Windows.Forms.Label()
            Me.ComboBox_ControllerLayout = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.GroupBox_Destination = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.Button_Add_Song = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.ComboBox_Sendto = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.Label_Queue = New System.Windows.Forms.Label()
            Me.CheckBox_FileNamesOnly = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.ComboBox_Theme = New Winamp_Song_Sender.Appearance.ThemedComboBox()
            Me.TabPage_Sendto = New Winamp_Song_Sender.Appearance.BufferedTabPage()
            Me.Button_Sendto_Delete = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_Redo_Sendto = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_Undo_Sendto = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_SearchFolder = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Label_Description_Status = New System.Windows.Forms.Label()
            Me.Label_Directory_Status = New System.Windows.Forms.Label()
            Me.Button_Sendto_Add = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Label_Sendto_Directory = New System.Windows.Forms.Label()
            Me.Label_Sendto_Description = New System.Windows.Forms.Label()
            Me.TextBox_Sendto_Description = New Winamp_Song_Sender.Appearance.ThemedTextBox()
            Me.TextBox_Sendto_Directory = New Winamp_Song_Sender.Appearance.ThemedTextBox()
            Me.ListView_Sendto = New Winamp_Song_Sender.ListView_Elektro()
            Me.ColumnHeader_Sendto_Index = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnHeader_Sendto_TagName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnHeader_Sendto_Directory = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.TabPage_Monitor = New Winamp_Song_Sender.Appearance.BufferedTabPage()
            Me.Label1 = New System.Windows.Forms.Label()
            Me.TextBox_Dir = New Winamp_Song_Sender.Appearance.ThemedTextBox()
            Me.Label_Dir = New System.Windows.Forms.Label()
            Me.Button_Redo_Monitor = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_Undo_Monitor = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Label_Info_Value = New System.Windows.Forms.Label()
            Me.GroupBox_WACC = New Winamp_Song_Sender.Appearance.ThemedGroupBox()
            Me.Label_TrackPosition = New Winamp_Song_Sender.Appearance.ThemedPlaybackLabel()
            Me.Button_WACC_Pause = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_WACC_Stop = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_WACC_Play = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_WACC_Previous = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_WACC_Next = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.GTrackBar_Volume = New Winamp_Song_Sender.Appearance.PlaybackTrackBar()
            Me.GTrackBar_TrackPosition = New Winamp_Song_Sender.Appearance.PlaybackTrackBar()
            Me.Label_Volume = New Winamp_Song_Sender.Appearance.ThemedPlaybackLabel()
            Me.Label_Title = New System.Windows.Forms.Label()
            Me.SongTitleLabel = New Winamp_Song_Sender.Appearance.ScrollingTitleLabel()
            Me.PictureBox_CoverArt = New Winamp_Song_Sender.Appearance.ThemedPictureBox()
            Me.TextBox_File = New Winamp_Song_Sender.Appearance.ThemedTextBox()
            Me.Label_Status = New System.Windows.Forms.Label()
            Me.Label_File = New System.Windows.Forms.Label()
            Me.ListView_Monitor = New Winamp_Song_Sender.ListView_Elektro()
            Me.ColumnHeader_Monitor_Index = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnHeader_Monitor_Song = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.ColumnHeader_Monitor_Sendto = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
            Me.Button_Send = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.TabControl1 = New Winamp_Song_Sender.Appearance.ThemedTabControl()
            Me.Panel_Compact = New Winamp_Song_Sender.Appearance.BufferedPanel()
            Me.Panel_WindowOptions = New Winamp_Song_Sender.Appearance.BufferedPanel()
            Me.CheckBox_TopMost = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.Button_CompactMode = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.Button_DisableCompactMode = New Winamp_Song_Sender.Appearance.ThemedButton()
            Me.CheckBox_ShowDetails = New Winamp_Song_Sender.Appearance.ThemedCheckBox()
            Me.ContextMenu_Monitor.SuspendLayout()
            Me.ContextMenu_Sendto.SuspendLayout()
            Me.TabPage_About.SuspendLayout()
            CType(Me.PictureBox_About, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.TabPage_Options.SuspendLayout()
            Me.GroupBox_NotificationSounds.SuspendLayout()
            Me.GroupBox_OptionsFile.SuspendLayout()
            Me.GroupBox_Hotkeys.SuspendLayout()
            Me.GroupBox_OptionsOther.SuspendLayout()
            CType(Me.PictureBox_GridlineColor, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox_OptionsMonitor.SuspendLayout()
            CType(Me.NumericUpDown_MonitorInterval, System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.NumericUpDown_RecoverInterval, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox_Destination.SuspendLayout()
            Me.TabPage_Sendto.SuspendLayout()
            Me.TabPage_Monitor.SuspendLayout()
            CType(Me.PictureBox_CoverArt, System.ComponentModel.ISupportInitialize).BeginInit()
            Me.GroupBox_WACC.SuspendLayout()
            Me.TabControl1.SuspendLayout()
            Me.Panel_WindowOptions.SuspendLayout()
            Me.SuspendLayout()
            '
            'ContextMenu_Monitor
            '
            Me.ContextMenu_Monitor.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.ContextMenu_Monitor.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuItem_Monitor_Explorer, Me.MenuItem_Monitor_ChangeDirectory, Me.MenuItem_Monitor_Copy, Me.MenuItem_Monitor_Delete, Me.MenuItem_Monitor_Clear})
            Me.ContextMenu_Monitor.Name = "Listview_ContextMenu"
            Me.ContextMenu_Monitor.Size = New System.Drawing.Size(186, 124)
            '
            'MenuItem_Monitor_Explorer
            '
            Me.MenuItem_Monitor_Explorer.Image = Global.Winamp_Song_Sender.My.Resources.Resources.Explorer_24x24
            Me.MenuItem_Monitor_Explorer.Name = "MenuItem_Monitor_Explorer"
            Me.MenuItem_Monitor_Explorer.Size = New System.Drawing.Size(185, 24)
            Me.MenuItem_Monitor_Explorer.Text = "Open in Explorer"
            '
            'MenuItem_Monitor_ChangeDirectory
            '
            Me.MenuItem_Monitor_ChangeDirectory.Image = Global.Winamp_Song_Sender.My.Resources.Resources.ContextMenu_Sendto_24x24
            Me.MenuItem_Monitor_ChangeDirectory.Name = "MenuItem_Monitor_ChangeDirectory"
            Me.MenuItem_Monitor_ChangeDirectory.Size = New System.Drawing.Size(185, 24)
            Me.MenuItem_Monitor_ChangeDirectory.Text = "Change Directory"
            '
            'MenuItem_Monitor_Copy
            '
            Me.MenuItem_Monitor_Copy.Image = Global.Winamp_Song_Sender.My.Resources.Resources.ContextMenu_Copy_24x24
            Me.MenuItem_Monitor_Copy.Name = "MenuItem_Monitor_Copy"
            Me.MenuItem_Monitor_Copy.Size = New System.Drawing.Size(185, 24)
            Me.MenuItem_Monitor_Copy.Text = "Copy Filename"
            '
            'MenuItem_Monitor_Delete
            '
            Me.MenuItem_Monitor_Delete.Image = Global.Winamp_Song_Sender.My.Resources.Resources.ContextMenu_Delete_24x24
            Me.MenuItem_Monitor_Delete.Name = "MenuItem_Monitor_Delete"
            Me.MenuItem_Monitor_Delete.Size = New System.Drawing.Size(185, 24)
            Me.MenuItem_Monitor_Delete.Text = "Delete Song"
            '
            'MenuItem_Monitor_Clear
            '
            Me.MenuItem_Monitor_Clear.Image = Global.Winamp_Song_Sender.My.Resources.Resources.ContextMenu_Clear_24x24
            Me.MenuItem_Monitor_Clear.Name = "MenuItem_Monitor_Clear"
            Me.MenuItem_Monitor_Clear.Size = New System.Drawing.Size(185, 24)
            Me.MenuItem_Monitor_Clear.Text = "Clear List"
            '
            'ContextMenu_Sendto
            '
            Me.ContextMenu_Sendto.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.ContextMenu_Sendto.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.MenuItem_Sendto_Explorer, Me.MenuItem_Sendto_Delete})
            Me.ContextMenu_Sendto.Name = "Listview_ContextMenu"
            Me.ContextMenu_Sendto.Size = New System.Drawing.Size(181, 52)
            '
            'MenuItem_Sendto_Explorer
            '
            Me.MenuItem_Sendto_Explorer.Image = Global.Winamp_Song_Sender.My.Resources.Resources.Explorer_24x24
            Me.MenuItem_Sendto_Explorer.Name = "MenuItem_Sendto_Explorer"
            Me.MenuItem_Sendto_Explorer.Size = New System.Drawing.Size(180, 24)
            Me.MenuItem_Sendto_Explorer.Text = "Open in Explorer"
            '
            'MenuItem_Sendto_Delete
            '
            Me.MenuItem_Sendto_Delete.Image = Global.Winamp_Song_Sender.My.Resources.Resources.ContextMenu_Delete_24x24
            Me.MenuItem_Sendto_Delete.Name = "MenuItem_Sendto_Delete"
            Me.MenuItem_Sendto_Delete.Size = New System.Drawing.Size(180, 24)
            Me.MenuItem_Sendto_Delete.Text = "Delete"
            '
            'ColorDialog1
            '
            Me.ColorDialog1.Color = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
            Me.ColorDialog1.FullOpen = True
            '
            'TabPage_About
            '
            Me.TabPage_About.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.TabPage_About.Controls.Add(Me.Label_About_Version)
            Me.TabPage_About.Controls.Add(Me.Label_About_Copyrigth)
            Me.TabPage_About.Controls.Add(Me.Label_About_Autor)
            Me.TabPage_About.Controls.Add(Me.LinkLabel_WinAmp)
            Me.TabPage_About.Controls.Add(Me.LinkLabel_GitHub)
            Me.TabPage_About.Controls.Add(Me.PictureBox_About)
            Me.TabPage_About.ForeColor = System.Drawing.Color.LightGray
            Me.TabPage_About.Location = New System.Drawing.Point(4, 28)
            Me.TabPage_About.Name = "TabPage_About"
            Me.TabPage_About.Size = New System.Drawing.Size(953, 550)
            Me.TabPage_About.TabIndex = 3
            Me.TabPage_About.Text = "About"
            '
            'Label_About_Version
            '
            Me.Label_About_Version.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.Label_About_Version.Font = New System.Drawing.Font("Segoe UI", 20.0!)
            Me.Label_About_Version.Location = New System.Drawing.Point(403, 178)
            Me.Label_About_Version.Name = "Label_About_Version"
            Me.Label_About_Version.Size = New System.Drawing.Size(415, 54)
            Me.Label_About_Version.TabIndex = 5
            Me.Label_About_Version.Text = "Winamp Song Sender"
            Me.Label_About_Version.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label_About_Copyrigth
            '
            Me.Label_About_Copyrigth.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.Label_About_Copyrigth.Location = New System.Drawing.Point(405, 274)
            Me.Label_About_Copyrigth.Name = "Label_About_Copyrigth"
            Me.Label_About_Copyrigth.Size = New System.Drawing.Size(390, 26)
            Me.Label_About_Copyrigth.TabIndex = 3
            Me.Label_About_Copyrigth.Text = "© ElektroStudios"
            '
            'Label_About_Autor
            '
            Me.Label_About_Autor.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.Label_About_Autor.Font = New System.Drawing.Font("Segoe UI", 12.0!)
            Me.Label_About_Autor.Location = New System.Drawing.Point(405, 237)
            Me.Label_About_Autor.Name = "Label_About_Autor"
            Me.Label_About_Autor.Size = New System.Drawing.Size(390, 32)
            Me.Label_About_Autor.TabIndex = 2
            Me.Label_About_Autor.Text = "Developed by Elektro"
            '
            'LinkLabel_WinAmp
            '
            Me.LinkLabel_WinAmp.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.LinkLabel_WinAmp.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.LinkLabel_WinAmp.Font = New System.Drawing.Font("Segoe UI", 10.0!)
            Me.LinkLabel_WinAmp.LinkColor = System.Drawing.Color.DarkSeaGreen
            Me.LinkLabel_WinAmp.Location = New System.Drawing.Point(562, 323)
            Me.LinkLabel_WinAmp.Name = "LinkLabel_WinAmp"
            Me.LinkLabel_WinAmp.Size = New System.Drawing.Size(155, 26)
            Me.LinkLabel_WinAmp.TabIndex = 1
            Me.LinkLabel_WinAmp.TabStop = True
            Me.LinkLabel_WinAmp.Text = "Winamp website"
            Me.LinkLabel_WinAmp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.LinkLabel_WinAmp.VisitedLinkColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            '
            'LinkLabel_GitHub
            '
            Me.LinkLabel_GitHub.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.LinkLabel_GitHub.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.LinkLabel_GitHub.Font = New System.Drawing.Font("Segoe UI", 10.0!)
            Me.LinkLabel_GitHub.LinkColor = System.Drawing.Color.DarkSeaGreen
            Me.LinkLabel_GitHub.Location = New System.Drawing.Point(405, 323)
            Me.LinkLabel_GitHub.Name = "LinkLabel_GitHub"
            Me.LinkLabel_GitHub.Size = New System.Drawing.Size(144, 26)
            Me.LinkLabel_GitHub.TabIndex = 4
            Me.LinkLabel_GitHub.TabStop = True
            Me.LinkLabel_GitHub.Text = "GitHub repository"
            Me.LinkLabel_GitHub.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            Me.LinkLabel_GitHub.VisitedLinkColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            '
            'PictureBox_About
            '
            Me.PictureBox_About.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.PictureBox_About.BackgroundImage = Global.Winamp_Song_Sender.My.Resources.Resources.Electro
            Me.PictureBox_About.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.PictureBox_About.Location = New System.Drawing.Point(178, 172)
            Me.PictureBox_About.Name = "PictureBox_About"
            Me.PictureBox_About.Size = New System.Drawing.Size(198, 198)
            Me.PictureBox_About.TabIndex = 0
            Me.PictureBox_About.TabStop = False
            '
            'TabPage_Options
            '
            Me.TabPage_Options.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.TabPage_Options.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.TabPage_Options.Controls.Add(Me.GroupBox_NotificationSounds)
            Me.TabPage_Options.Controls.Add(Me.GroupBox_OptionsFile)
            Me.TabPage_Options.Controls.Add(Me.GroupBox_Hotkeys)
            Me.TabPage_Options.Controls.Add(Me.GroupBox_OptionsOther)
            Me.TabPage_Options.Controls.Add(Me.CheckBox_Save_Options)
            Me.TabPage_Options.Controls.Add(Me.GroupBox_OptionsMonitor)
            Me.TabPage_Options.ForeColor = System.Drawing.Color.LightGray
            Me.TabPage_Options.Location = New System.Drawing.Point(4, 28)
            Me.TabPage_Options.Name = "TabPage_Options"
            Me.TabPage_Options.Padding = New System.Windows.Forms.Padding(3)
            Me.TabPage_Options.Size = New System.Drawing.Size(953, 550)
            Me.TabPage_Options.TabIndex = 1
            Me.TabPage_Options.Text = "Options"
            '
            'GroupBox_NotificationSounds
            '
            Me.GroupBox_NotificationSounds.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.GroupBox_NotificationSounds.Controls.Add(Me.CheckBox_Play_Sound_Error)
            Me.GroupBox_NotificationSounds.Controls.Add(Me.CheckBox_Play_Sound_Success)
            Me.GroupBox_NotificationSounds.Controls.Add(Me.Label_Options_Volume)
            Me.GroupBox_NotificationSounds.Controls.Add(Me.TrackBar_Options_Volume)
            Me.GroupBox_NotificationSounds.Controls.Add(Me.Label_Options_Volume_Indicator)
            Me.GroupBox_NotificationSounds.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_NotificationSounds.Location = New System.Drawing.Point(623, 324)
            Me.GroupBox_NotificationSounds.Name = "GroupBox_NotificationSounds"
            Me.GroupBox_NotificationSounds.Size = New System.Drawing.Size(270, 124)
            Me.GroupBox_NotificationSounds.TabIndex = 4
            Me.GroupBox_NotificationSounds.TabStop = False
            Me.GroupBox_NotificationSounds.Text = "Notification sounds"
            '
            'CheckBox_Play_Sound_Error
            '
            Me.CheckBox_Play_Sound_Error.AutoSize = True
            Me.CheckBox_Play_Sound_Error.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Play_Sound_Error.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Play_Sound_Error.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Play_Sound_Error.Location = New System.Drawing.Point(16, 26)
            Me.CheckBox_Play_Sound_Error.Name = "CheckBox_Play_Sound_Error"
            Me.CheckBox_Play_Sound_Error.Size = New System.Drawing.Size(149, 23)
            Me.CheckBox_Play_Sound_Error.TabIndex = 0
            Me.CheckBox_Play_Sound_Error.Text = "Play sound on error"
            Me.CheckBox_Play_Sound_Error.UseVisualStyleBackColor = True
            '
            'CheckBox_Play_Sound_Success
            '
            Me.CheckBox_Play_Sound_Success.AutoSize = True
            Me.CheckBox_Play_Sound_Success.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Play_Sound_Success.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Play_Sound_Success.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Play_Sound_Success.Location = New System.Drawing.Point(16, 56)
            Me.CheckBox_Play_Sound_Success.Name = "CheckBox_Play_Sound_Success"
            Me.CheckBox_Play_Sound_Success.Size = New System.Drawing.Size(164, 23)
            Me.CheckBox_Play_Sound_Success.TabIndex = 1
            Me.CheckBox_Play_Sound_Success.Text = "Play sound on success"
            Me.CheckBox_Play_Sound_Success.UseVisualStyleBackColor = True
            '
            'Label_Options_Volume
            '
            Me.Label_Options_Volume.AutoSize = True
            Me.Label_Options_Volume.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Options_Volume.Location = New System.Drawing.Point(16, 89)
            Me.Label_Options_Volume.Name = "Label_Options_Volume"
            Me.Label_Options_Volume.Size = New System.Drawing.Size(55, 19)
            Me.Label_Options_Volume.TabIndex = 2
            Me.Label_Options_Volume.Text = "Volume"
            '
            'TrackBar_Options_Volume
            '
            Me.TrackBar_Options_Volume.ArrowColorDown = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.ArrowColorHover = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.ArrowColorUp = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.TrackBar_Options_Volume.BrushDirection = System.Drawing.Drawing2D.LinearGradientMode.Vertical
            Me.TrackBar_Options_Volume.BrushStyle = gTrackBar.gTrackBar.eBrushStyle.Linear
            Me.TrackBar_Options_Volume.ChangeLarge = 5
            Me.TrackBar_Options_Volume.ChangeSmall = 2
            ColorPack1.Border = System.Drawing.Color.Black
            ColorPack1.Face = System.Drawing.Color.Black
            ColorPack1.Highlight = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(126, Byte), Integer))
            Me.TrackBar_Options_Volume.ColorDown = ColorPack1
            ColorPack2.Border = System.Drawing.Color.Black
            ColorPack2.Face = System.Drawing.Color.Black
            ColorPack2.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.ColorHover = ColorPack2
            ColorPack3.Border = System.Drawing.Color.Black
            ColorPack3.Face = System.Drawing.Color.Black
            ColorPack3.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.ColorUp = ColorPack3
            Me.TrackBar_Options_Volume.Cursor = System.Windows.Forms.Cursors.Hand
            Me.TrackBar_Options_Volume.FloatValue = False
            Me.TrackBar_Options_Volume.JumpToMouse = True
            Me.TrackBar_Options_Volume.Label = ""
            Me.TrackBar_Options_Volume.LabelColor = System.Drawing.Color.LightGray
            Me.TrackBar_Options_Volume.Location = New System.Drawing.Point(77, 87)
            Me.TrackBar_Options_Volume.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
            Me.TrackBar_Options_Volume.MaxValue = 100
            Me.TrackBar_Options_Volume.MinValue = 1
            Me.TrackBar_Options_Volume.Name = "TrackBar_Options_Volume"
            Me.TrackBar_Options_Volume.ShowFocus = False
            Me.TrackBar_Options_Volume.Size = New System.Drawing.Size(127, 26)
            ColorLinearGradient1.ColorA = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            ColorLinearGradient1.ColorB = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.TrackBar_Options_Volume.SliderColorLow = ColorLinearGradient1
            Me.TrackBar_Options_Volume.SliderHighlightPt = CType(resources.GetObject("TrackBar_Options_Volume.SliderHighlightPt"), System.Drawing.PointF)
            Me.TrackBar_Options_Volume.SliderShape = gTrackBar.gTrackBar.eShape.Rectangle
            Me.TrackBar_Options_Volume.SliderSize = New System.Drawing.Size(7, 13)
            Me.TrackBar_Options_Volume.SliderWidthHigh = 4.0!
            Me.TrackBar_Options_Volume.SliderWidthLow = 4.0!
            Me.TrackBar_Options_Volume.TabIndex = 3
            Me.TrackBar_Options_Volume.TickThickness = 1.0!
            Me.TrackBar_Options_Volume.UpDownShow = False
            Me.TrackBar_Options_Volume.Value = 100
            Me.TrackBar_Options_Volume.ValueAdjusted = 100.0!
            Me.TrackBar_Options_Volume.ValueBoxBackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.TrackBar_Options_Volume.ValueBoxBorder = System.Drawing.Color.DarkSeaGreen
            Me.TrackBar_Options_Volume.ValueBoxFont = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.TrackBar_Options_Volume.ValueBoxFontColor = System.Drawing.Color.LightGray
            Me.TrackBar_Options_Volume.ValueDivisor = gTrackBar.gTrackBar.eValueDivisor.e1
            Me.TrackBar_Options_Volume.ValueStrFormat = ""
            '
            'Label_Options_Volume_Indicator
            '
            Me.Label_Options_Volume_Indicator.AutoSize = True
            Me.Label_Options_Volume_Indicator.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Options_Volume_Indicator.Location = New System.Drawing.Point(208, 89)
            Me.Label_Options_Volume_Indicator.Name = "Label_Options_Volume_Indicator"
            Me.Label_Options_Volume_Indicator.Size = New System.Drawing.Size(28, 19)
            Me.Label_Options_Volume_Indicator.TabIndex = 4
            Me.Label_Options_Volume_Indicator.Text = "0%"
            '
            'GroupBox_OptionsFile
            '
            Me.GroupBox_OptionsFile.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.GroupBox_OptionsFile.Controls.Add(Me.CheckBox_Make_Dirs)
            Me.GroupBox_OptionsFile.Controls.Add(Me.CheckBox_Overwrite_Files)
            Me.GroupBox_OptionsFile.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_OptionsFile.ForeColor = System.Drawing.Color.LightGray
            Me.GroupBox_OptionsFile.Location = New System.Drawing.Point(59, 324)
            Me.GroupBox_OptionsFile.Name = "GroupBox_OptionsFile"
            Me.GroupBox_OptionsFile.Size = New System.Drawing.Size(270, 124)
            Me.GroupBox_OptionsFile.TabIndex = 2
            Me.GroupBox_OptionsFile.TabStop = False
            Me.GroupBox_OptionsFile.Text = "Files"
            '
            'CheckBox_Make_Dirs
            '
            Me.CheckBox_Make_Dirs.AutoSize = True
            Me.CheckBox_Make_Dirs.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Make_Dirs.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Make_Dirs.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Make_Dirs.Location = New System.Drawing.Point(16, 26)
            Me.CheckBox_Make_Dirs.Name = "CheckBox_Make_Dirs"
            Me.CheckBox_Make_Dirs.Size = New System.Drawing.Size(185, 23)
            Me.CheckBox_Make_Dirs.TabIndex = 0
            Me.CheckBox_Make_Dirs.Text = "Create missing directories"
            Me.CheckBox_Make_Dirs.UseVisualStyleBackColor = True
            '
            'CheckBox_Overwrite_Files
            '
            Me.CheckBox_Overwrite_Files.AutoSize = True
            Me.CheckBox_Overwrite_Files.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Overwrite_Files.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Overwrite_Files.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Overwrite_Files.Location = New System.Drawing.Point(16, 56)
            Me.CheckBox_Overwrite_Files.Name = "CheckBox_Overwrite_Files"
            Me.CheckBox_Overwrite_Files.Size = New System.Drawing.Size(165, 23)
            Me.CheckBox_Overwrite_Files.TabIndex = 1
            Me.CheckBox_Overwrite_Files.Text = "Overwrite existing files"
            Me.CheckBox_Overwrite_Files.UseVisualStyleBackColor = True
            '
            'GroupBox_Hotkeys
            '
            Me.GroupBox_Hotkeys.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_AddSong)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_AddSong)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_Next)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_Previous)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_Stop)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_Play)
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_Play)
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_Stop)
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_Previous)
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_Next)
            Me.GroupBox_Hotkeys.Controls.Add(Me.ComboBox_Hotkey_Pause)
            Me.GroupBox_Hotkeys.Controls.Add(Me.Label_Hotkey_Pause)
            Me.GroupBox_Hotkeys.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_Hotkeys.ForeColor = System.Drawing.Color.LightGray
            Me.GroupBox_Hotkeys.Location = New System.Drawing.Point(623, 60)
            Me.GroupBox_Hotkeys.Name = "GroupBox_Hotkeys"
            Me.GroupBox_Hotkeys.Size = New System.Drawing.Size(270, 252)
            Me.GroupBox_Hotkeys.TabIndex = 1
            Me.GroupBox_Hotkeys.TabStop = False
            Me.GroupBox_Hotkeys.Text = "Hotkeys"
            '
            'ComboBox_Hotkey_AddSong
            '
            Me.ComboBox_Hotkey_AddSong.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_AddSong.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_AddSong.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_AddSong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_AddSong.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_AddSong.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_AddSong.FormattingEnabled = True
            Me.ComboBox_Hotkey_AddSong.ItemHeight = 22
            Me.ComboBox_Hotkey_AddSong.Location = New System.Drawing.Point(102, 206)
            Me.ComboBox_Hotkey_AddSong.Name = "ComboBox_Hotkey_AddSong"
            Me.ComboBox_Hotkey_AddSong.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_AddSong.TabIndex = 5
            '
            'Label_Hotkey_AddSong
            '
            Me.Label_Hotkey_AddSong.AutoSize = True
            Me.Label_Hotkey_AddSong.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_AddSong.Location = New System.Drawing.Point(16, 210)
            Me.Label_Hotkey_AddSong.Name = "Label_Hotkey_AddSong"
            Me.Label_Hotkey_AddSong.Size = New System.Drawing.Size(69, 19)
            Me.Label_Hotkey_AddSong.TabIndex = 10
            Me.Label_Hotkey_AddSong.Text = "Add Song"
            '
            'Label_Hotkey_Next
            '
            Me.Label_Hotkey_Next.AutoSize = True
            Me.Label_Hotkey_Next.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_Next.Location = New System.Drawing.Point(16, 174)
            Me.Label_Hotkey_Next.Name = "Label_Hotkey_Next"
            Me.Label_Hotkey_Next.Size = New System.Drawing.Size(37, 19)
            Me.Label_Hotkey_Next.TabIndex = 8
            Me.Label_Hotkey_Next.Text = "Next"
            '
            'Label_Hotkey_Previous
            '
            Me.Label_Hotkey_Previous.AutoSize = True
            Me.Label_Hotkey_Previous.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_Previous.Location = New System.Drawing.Point(16, 138)
            Me.Label_Hotkey_Previous.Name = "Label_Hotkey_Previous"
            Me.Label_Hotkey_Previous.Size = New System.Drawing.Size(61, 19)
            Me.Label_Hotkey_Previous.TabIndex = 6
            Me.Label_Hotkey_Previous.Text = "Previous"
            '
            'Label_Hotkey_Stop
            '
            Me.Label_Hotkey_Stop.AutoSize = True
            Me.Label_Hotkey_Stop.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_Stop.Location = New System.Drawing.Point(16, 102)
            Me.Label_Hotkey_Stop.Name = "Label_Hotkey_Stop"
            Me.Label_Hotkey_Stop.Size = New System.Drawing.Size(37, 19)
            Me.Label_Hotkey_Stop.TabIndex = 4
            Me.Label_Hotkey_Stop.Text = "Stop"
            '
            'Label_Hotkey_Play
            '
            Me.Label_Hotkey_Play.AutoSize = True
            Me.Label_Hotkey_Play.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_Play.Location = New System.Drawing.Point(16, 30)
            Me.Label_Hotkey_Play.Name = "Label_Hotkey_Play"
            Me.Label_Hotkey_Play.Size = New System.Drawing.Size(34, 19)
            Me.Label_Hotkey_Play.TabIndex = 0
            Me.Label_Hotkey_Play.Text = "Play"
            '
            'ComboBox_Hotkey_Play
            '
            Me.ComboBox_Hotkey_Play.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_Play.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_Play.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_Play.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_Play.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_Play.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_Play.FormattingEnabled = True
            Me.ComboBox_Hotkey_Play.ItemHeight = 22
            Me.ComboBox_Hotkey_Play.Location = New System.Drawing.Point(102, 26)
            Me.ComboBox_Hotkey_Play.Name = "ComboBox_Hotkey_Play"
            Me.ComboBox_Hotkey_Play.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_Play.TabIndex = 0
            '
            'ComboBox_Hotkey_Stop
            '
            Me.ComboBox_Hotkey_Stop.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_Stop.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_Stop.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_Stop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_Stop.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_Stop.FormattingEnabled = True
            Me.ComboBox_Hotkey_Stop.ItemHeight = 22
            Me.ComboBox_Hotkey_Stop.Location = New System.Drawing.Point(102, 98)
            Me.ComboBox_Hotkey_Stop.Name = "ComboBox_Hotkey_Stop"
            Me.ComboBox_Hotkey_Stop.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_Stop.TabIndex = 2
            '
            'ComboBox_Hotkey_Previous
            '
            Me.ComboBox_Hotkey_Previous.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_Previous.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_Previous.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_Previous.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_Previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_Previous.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_Previous.FormattingEnabled = True
            Me.ComboBox_Hotkey_Previous.ItemHeight = 22
            Me.ComboBox_Hotkey_Previous.Location = New System.Drawing.Point(102, 134)
            Me.ComboBox_Hotkey_Previous.Name = "ComboBox_Hotkey_Previous"
            Me.ComboBox_Hotkey_Previous.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_Previous.TabIndex = 3
            '
            'ComboBox_Hotkey_Next
            '
            Me.ComboBox_Hotkey_Next.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_Next.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_Next.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_Next.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_Next.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_Next.FormattingEnabled = True
            Me.ComboBox_Hotkey_Next.ItemHeight = 22
            Me.ComboBox_Hotkey_Next.Location = New System.Drawing.Point(102, 170)
            Me.ComboBox_Hotkey_Next.Name = "ComboBox_Hotkey_Next"
            Me.ComboBox_Hotkey_Next.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_Next.TabIndex = 4
            '
            'ComboBox_Hotkey_Pause
            '
            Me.ComboBox_Hotkey_Pause.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Hotkey_Pause.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Hotkey_Pause.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Hotkey_Pause.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Hotkey_Pause.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Hotkey_Pause.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Hotkey_Pause.FormattingEnabled = True
            Me.ComboBox_Hotkey_Pause.ItemHeight = 22
            Me.ComboBox_Hotkey_Pause.Location = New System.Drawing.Point(102, 62)
            Me.ComboBox_Hotkey_Pause.Name = "ComboBox_Hotkey_Pause"
            Me.ComboBox_Hotkey_Pause.Size = New System.Drawing.Size(152, 28)
            Me.ComboBox_Hotkey_Pause.TabIndex = 1
            '
            'Label_Hotkey_Pause
            '
            Me.Label_Hotkey_Pause.AutoSize = True
            Me.Label_Hotkey_Pause.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Hotkey_Pause.Location = New System.Drawing.Point(16, 66)
            Me.Label_Hotkey_Pause.Name = "Label_Hotkey_Pause"
            Me.Label_Hotkey_Pause.Size = New System.Drawing.Size(45, 19)
            Me.Label_Hotkey_Pause.TabIndex = 2
            Me.Label_Hotkey_Pause.Text = "Pause"
            '
            'GroupBox_OptionsOther
            '
            Me.GroupBox_OptionsOther.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.GroupBox_OptionsOther.Controls.Add(Me.PictureBox_GridlineColor)
            Me.GroupBox_OptionsOther.Controls.Add(Me.Label_GridlineColor)
            Me.GroupBox_OptionsOther.Controls.Add(Me.CheckBox_HideGridLines)
            Me.GroupBox_OptionsOther.Controls.Add(Me.CheckBox_ShowCoverArt)
            Me.GroupBox_OptionsOther.Controls.Add(Me.CheckBox_SnapWindow)
            Me.GroupBox_OptionsOther.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_OptionsOther.ForeColor = System.Drawing.Color.LightGray
            Me.GroupBox_OptionsOther.Location = New System.Drawing.Point(341, 324)
            Me.GroupBox_OptionsOther.Name = "GroupBox_OptionsOther"
            Me.GroupBox_OptionsOther.Size = New System.Drawing.Size(270, 150)
            Me.GroupBox_OptionsOther.TabIndex = 3
            Me.GroupBox_OptionsOther.TabStop = False
            Me.GroupBox_OptionsOther.Text = "Personalization"
            '
            'PictureBox_GridlineColor
            '
            Me.PictureBox_GridlineColor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PictureBox_GridlineColor.Cursor = System.Windows.Forms.Cursors.Hand
            Me.PictureBox_GridlineColor.Location = New System.Drawing.Point(136, 57)
            Me.PictureBox_GridlineColor.Name = "PictureBox_GridlineColor"
            Me.PictureBox_GridlineColor.Size = New System.Drawing.Size(46, 19)
            Me.PictureBox_GridlineColor.TabIndex = 4
            Me.PictureBox_GridlineColor.TabStop = False
            '
            'Label_GridlineColor
            '
            Me.Label_GridlineColor.AutoSize = True
            Me.Label_GridlineColor.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_GridlineColor.Location = New System.Drawing.Point(16, 58)
            Me.Label_GridlineColor.Name = "Label_GridlineColor"
            Me.Label_GridlineColor.Size = New System.Drawing.Size(90, 19)
            Me.Label_GridlineColor.TabIndex = 0
            Me.Label_GridlineColor.Text = "Gridline color"
            '
            'CheckBox_HideGridLines
            '
            Me.CheckBox_HideGridLines.AutoSize = True
            Me.CheckBox_HideGridLines.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_HideGridLines.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_HideGridLines.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_HideGridLines.Location = New System.Drawing.Point(16, 26)
            Me.CheckBox_HideGridLines.Name = "CheckBox_HideGridLines"
            Me.CheckBox_HideGridLines.Size = New System.Drawing.Size(111, 23)
            Me.CheckBox_HideGridLines.TabIndex = 3
            Me.CheckBox_HideGridLines.Text = "Hide gridlines"
            Me.CheckBox_HideGridLines.UseVisualStyleBackColor = True
            '
            'CheckBox_ShowCoverArt
            '
            Me.CheckBox_ShowCoverArt.AutoSize = True
            Me.CheckBox_ShowCoverArt.Checked = True
            Me.CheckBox_ShowCoverArt.CheckState = System.Windows.Forms.CheckState.Checked
            Me.CheckBox_ShowCoverArt.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_ShowCoverArt.AccessibleDescription = "Show the current song's cover art in Main and compact mode."
            Me.CheckBox_ShowCoverArt.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_ShowCoverArt.Location = New System.Drawing.Point(16, 86)
            Me.CheckBox_ShowCoverArt.Name = "CheckBox_ShowCoverArt"
            Me.CheckBox_ShowCoverArt.Size = New System.Drawing.Size(125, 23)
            Me.CheckBox_ShowCoverArt.TabIndex = 5
            Me.CheckBox_ShowCoverArt.Text = "Show cover art"
            Me.CheckBox_ShowCoverArt.UseVisualStyleBackColor = True
            '
            'CheckBox_SnapWindow
            '
            Me.CheckBox_SnapWindow.AutoSize = True
            Me.CheckBox_SnapWindow.Checked = True
            Me.CheckBox_SnapWindow.CheckState = System.Windows.Forms.CheckState.Checked
            Me.CheckBox_SnapWindow.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_SnapWindow.AccessibleDescription = "Snap the window to the edges of the screen in Main and compact mode."
            Me.CheckBox_SnapWindow.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_SnapWindow.Location = New System.Drawing.Point(16, 116)
            Me.CheckBox_SnapWindow.Name = "CheckBox_SnapWindow"
            Me.CheckBox_SnapWindow.Size = New System.Drawing.Size(206, 23)
            Me.CheckBox_SnapWindow.TabIndex = 6
            Me.CheckBox_SnapWindow.Text = "Snap window to screen edges"
            Me.CheckBox_SnapWindow.UseVisualStyleBackColor = True
            '
            'CheckBox_Save_Options
            '
            Me.CheckBox_Save_Options.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.CheckBox_Save_Options.AutoSize = True
            Me.CheckBox_Save_Options.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Save_Options.ForeColor = System.Drawing.Color.LightGray
            Me.CheckBox_Save_Options.Location = New System.Drawing.Point(59, 465)
            Me.CheckBox_Save_Options.Name = "CheckBox_Save_Options"
            Me.CheckBox_Save_Options.Size = New System.Drawing.Size(185, 21)
            Me.CheckBox_Save_Options.TabIndex = 5
            Me.CheckBox_Save_Options.Text = "Remember current settings"
            Me.CheckBox_Save_Options.UseVisualStyleBackColor = True
            '
            'GroupBox_OptionsMonitor
            '
            Me.GroupBox_OptionsMonitor.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.CheckBox_AdvanceOnSeekEnd)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.Label_MonitorInterval_Value)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.NumericUpDown_MonitorInterval)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.Label_MonitorInterval_description)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.Label_RecoverInterval_Value)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.NumericUpDown_RecoverInterval)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.Label_RecoverInterval_Description)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.CheckBox_Focus_WinAmp)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.CheckBox_CloseWinAmp)
            Me.GroupBox_OptionsMonitor.Controls.Add(Me.CheckBox_Show_Description)
            Me.GroupBox_OptionsMonitor.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_OptionsMonitor.ForeColor = System.Drawing.Color.LightGray
            Me.GroupBox_OptionsMonitor.Location = New System.Drawing.Point(59, 60)
            Me.GroupBox_OptionsMonitor.Name = "GroupBox_OptionsMonitor"
            Me.GroupBox_OptionsMonitor.Size = New System.Drawing.Size(552, 252)
            Me.GroupBox_OptionsMonitor.TabIndex = 0
            Me.GroupBox_OptionsMonitor.TabStop = False
            Me.GroupBox_OptionsMonitor.Text = "Playback"
            '
            'CheckBox_AdvanceOnSeekEnd
            '
            Me.CheckBox_AdvanceOnSeekEnd.AutoSize = True
            Me.CheckBox_AdvanceOnSeekEnd.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_AdvanceOnSeekEnd.Location = New System.Drawing.Point(16, 137)
            Me.CheckBox_AdvanceOnSeekEnd.Name = "CheckBox_AdvanceOnSeekEnd"
            Me.CheckBox_AdvanceOnSeekEnd.Size = New System.Drawing.Size(313, 23)
            Me.CheckBox_AdvanceOnSeekEnd.TabIndex = 3
            Me.CheckBox_AdvanceOnSeekEnd.Text = "Skip to the next song when seeking to the end"
            Me.CheckBox_AdvanceOnSeekEnd.UseVisualStyleBackColor = True
            '
            'Label_MonitorInterval_Value
            '
            Me.Label_MonitorInterval_Value.AutoSize = True
            Me.Label_MonitorInterval_Value.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_MonitorInterval_Value.Location = New System.Drawing.Point(244, 174)
            Me.Label_MonitorInterval_Value.Name = "Label_MonitorInterval_Value"
            Me.Label_MonitorInterval_Value.Size = New System.Drawing.Size(82, 19)
            Me.Label_MonitorInterval_Value.TabIndex = 23
            Me.Label_MonitorInterval_Value.Text = "milliseconds"
            '
            'NumericUpDown_MonitorInterval
            '
            Me.NumericUpDown_MonitorInterval.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.NumericUpDown_MonitorInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.NumericUpDown_MonitorInterval.Font = New System.Drawing.Font("Segoe UI", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.NumericUpDown_MonitorInterval.ForeColor = System.Drawing.Color.LightGray
            Me.NumericUpDown_MonitorInterval.Location = New System.Drawing.Point(158, 171)
            Me.NumericUpDown_MonitorInterval.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
            Me.NumericUpDown_MonitorInterval.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            Me.NumericUpDown_MonitorInterval.Name = "NumericUpDown_MonitorInterval"
            Me.NumericUpDown_MonitorInterval.Size = New System.Drawing.Size(75, 25)
            Me.NumericUpDown_MonitorInterval.TabIndex = 4
            Me.NumericUpDown_MonitorInterval.Value = New Decimal(New Integer() {100, 0, 0, 0})
            '
            'Label_MonitorInterval_description
            '
            Me.Label_MonitorInterval_description.AutoSize = True
            Me.Label_MonitorInterval_description.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_MonitorInterval_description.Location = New System.Drawing.Point(16, 174)
            Me.Label_MonitorInterval_description.Name = "Label_MonitorInterval_description"
            Me.Label_MonitorInterval_description.Size = New System.Drawing.Size(103, 19)
            Me.Label_MonitorInterval_description.TabIndex = 22
            Me.Label_MonitorInterval_description.Text = "Update interval"
            '
            'Label_RecoverInterval_Value
            '
            Me.Label_RecoverInterval_Value.AutoSize = True
            Me.Label_RecoverInterval_Value.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_RecoverInterval_Value.Location = New System.Drawing.Point(244, 210)
            Me.Label_RecoverInterval_Value.Name = "Label_RecoverInterval_Value"
            Me.Label_RecoverInterval_Value.Size = New System.Drawing.Size(58, 19)
            Me.Label_RecoverInterval_Value.TabIndex = 20
            Me.Label_RecoverInterval_Value.Text = "seconds"
            '
            'NumericUpDown_RecoverInterval
            '
            Me.NumericUpDown_RecoverInterval.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.NumericUpDown_RecoverInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.NumericUpDown_RecoverInterval.Font = New System.Drawing.Font("Segoe UI", 10.125!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.NumericUpDown_RecoverInterval.ForeColor = System.Drawing.Color.LightGray
            Me.NumericUpDown_RecoverInterval.Location = New System.Drawing.Point(158, 207)
            Me.NumericUpDown_RecoverInterval.Maximum = New Decimal(New Integer() {9999, 0, 0, 0})
            Me.NumericUpDown_RecoverInterval.Minimum = New Decimal(New Integer() {10, 0, 0, 0})
            Me.NumericUpDown_RecoverInterval.Name = "NumericUpDown_RecoverInterval"
            Me.NumericUpDown_RecoverInterval.Size = New System.Drawing.Size(75, 25)
            Me.NumericUpDown_RecoverInterval.TabIndex = 5
            Me.NumericUpDown_RecoverInterval.Value = New Decimal(New Integer() {300, 0, 0, 0})
            '
            'Label_RecoverInterval_Description
            '
            Me.Label_RecoverInterval_Description.AutoSize = True
            Me.Label_RecoverInterval_Description.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_RecoverInterval_Description.Location = New System.Drawing.Point(16, 210)
            Me.Label_RecoverInterval_Description.Name = "Label_RecoverInterval_Description"
            Me.Label_RecoverInterval_Description.Size = New System.Drawing.Size(102, 19)
            Me.Label_RecoverInterval_Description.TabIndex = 19
            Me.Label_RecoverInterval_Description.Text = "Backup interval"
            '
            'CheckBox_Focus_WinAmp
            '
            Me.CheckBox_Focus_WinAmp.AutoSize = True
            Me.CheckBox_Focus_WinAmp.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Focus_WinAmp.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Focus_WinAmp.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Focus_WinAmp.Location = New System.Drawing.Point(16, 65)
            Me.CheckBox_Focus_WinAmp.Name = "CheckBox_Focus_WinAmp"
            Me.CheckBox_Focus_WinAmp.Size = New System.Drawing.Size(241, 23)
            Me.CheckBox_Focus_WinAmp.TabIndex = 1
            Me.CheckBox_Focus_WinAmp.Text = "Focus Winamp after adding a song"
            Me.CheckBox_Focus_WinAmp.UseVisualStyleBackColor = True
            '
            'CheckBox_CloseWinAmp
            '
            Me.CheckBox_CloseWinAmp.AutoSize = True
            Me.CheckBox_CloseWinAmp.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_CloseWinAmp.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_CloseWinAmp.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_CloseWinAmp.Location = New System.Drawing.Point(16, 101)
            Me.CheckBox_CloseWinAmp.Name = "CheckBox_CloseWinAmp"
            Me.CheckBox_CloseWinAmp.Size = New System.Drawing.Size(161, 23)
            Me.CheckBox_CloseWinAmp.TabIndex = 2
            Me.CheckBox_CloseWinAmp.Text = "Close Winamp on exit"
            Me.CheckBox_CloseWinAmp.UseVisualStyleBackColor = True
            '
            'CheckBox_Show_Description
            '
            Me.CheckBox_Show_Description.AutoSize = True
            Me.CheckBox_Show_Description.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_Show_Description.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.CheckBox_Show_Description.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.CheckBox_Show_Description.Location = New System.Drawing.Point(16, 29)
            Me.CheckBox_Show_Description.Name = "CheckBox_Show_Description"
            Me.CheckBox_Show_Description.Size = New System.Drawing.Size(334, 23)
            Me.CheckBox_Show_Description.TabIndex = 0
            Me.CheckBox_Show_Description.Text = "Show destination descriptions instead of full paths"
            Me.CheckBox_Show_Description.UseVisualStyleBackColor = True
            '
            'Label_Theme
            '
            Me.Label_Theme.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Theme.Location = New System.Drawing.Point(590, 4)
            Me.Label_Theme.Name = "Label_Theme"
            Me.Label_Theme.Size = New System.Drawing.Size(62, 26)
            Me.Label_Theme.TabIndex = 4
            Me.Label_Theme.Text = "Theme"
            Me.Label_Theme.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label_ControllerLayout
            '
            Me.Label_ControllerLayout.Location = New System.Drawing.Point(340, 4)
            Me.Label_ControllerLayout.Name = "Label_ControllerLayout"
            Me.Label_ControllerLayout.Size = New System.Drawing.Size(62, 26)
            Me.Label_ControllerLayout.TabIndex = 2
            Me.Label_ControllerLayout.Text = "Layout"
            Me.Label_ControllerLayout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'ComboBox_ControllerLayout
            '
            Me.ComboBox_ControllerLayout.AccessibleName = "Playback layout"
            Me.ComboBox_ControllerLayout.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_ControllerLayout.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_ControllerLayout.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_ControllerLayout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_ControllerLayout.ItemHeight = 21
            Me.ComboBox_ControllerLayout.Location = New System.Drawing.Point(402, 4)
            Me.ComboBox_ControllerLayout.MaxDropDownItems = 14
            Me.ComboBox_ControllerLayout.Name = "ComboBox_ControllerLayout"
            Me.ComboBox_ControllerLayout.Size = New System.Drawing.Size(164, 27)
            Me.ComboBox_ControllerLayout.TabIndex = 3
            '
            'GroupBox_Destination
            '
            Me.GroupBox_Destination.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.GroupBox_Destination.Controls.Add(Me.Button_Add_Song)
            Me.GroupBox_Destination.Controls.Add(Me.ComboBox_Sendto)
            Me.GroupBox_Destination.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_Destination.Location = New System.Drawing.Point(520, 135)
            Me.GroupBox_Destination.Name = "GroupBox_Destination"
            Me.GroupBox_Destination.Size = New System.Drawing.Size(414, 70)
            Me.GroupBox_Destination.TabIndex = 6
            Me.GroupBox_Destination.TabStop = False
            Me.GroupBox_Destination.Text = "Destination"
            '
            'Button_Add_Song
            '
            Me.Button_Add_Song.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Add_Song.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Add_Song.Enabled = False
            Me.Button_Add_Song.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Add_Song.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Add_Song.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Add_Song.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Add_Song.Location = New System.Drawing.Point(300, 31)
            Me.Button_Add_Song.Name = "Button_Add_Song"
            Me.Button_Add_Song.Size = New System.Drawing.Size(106, 32)
            Me.Button_Add_Song.TabIndex = 7
            Me.Button_Add_Song.Text = "Add song"
            Me.Button_Add_Song.UseVisualStyleBackColor = False
            '
            'ComboBox_Sendto
            '
            Me.ComboBox_Sendto.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Sendto.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Sendto.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Sendto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Sendto.Enabled = False
            Me.ComboBox_Sendto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Sendto.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Sendto.FormattingEnabled = True
            Me.ComboBox_Sendto.ItemHeight = 22
            Me.ComboBox_Sendto.Location = New System.Drawing.Point(8, 34)
            Me.ComboBox_Sendto.Name = "ComboBox_Sendto"
            Me.ComboBox_Sendto.Size = New System.Drawing.Size(284, 28)
            Me.ComboBox_Sendto.Sorted = True
            Me.ComboBox_Sendto.TabIndex = 6
            '
            'Label_Queue
            '
            Me.Label_Queue.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
            Me.Label_Queue.Location = New System.Drawing.Point(16, 260)
            Me.Label_Queue.Name = "Label_Queue"
            Me.Label_Queue.Size = New System.Drawing.Size(94, 24)
            Me.Label_Queue.TabIndex = 21
            Me.Label_Queue.Text = "Queue"
            '
            'CheckBox_FileNamesOnly
            '
            Me.CheckBox_FileNamesOnly.Location = New System.Drawing.Point(116, 257)
            Me.CheckBox_FileNamesOnly.Name = "CheckBox_FileNamesOnly"
            Me.CheckBox_FileNamesOnly.Size = New System.Drawing.Size(220, 26)
            Me.CheckBox_FileNamesOnly.TabIndex = 22
            Me.CheckBox_FileNamesOnly.Text = "Show filenames only"
            '
            'ComboBox_Theme
            '
            Me.ComboBox_Theme.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.ComboBox_Theme.Cursor = System.Windows.Forms.Cursors.Hand
            Me.ComboBox_Theme.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
            Me.ComboBox_Theme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.ComboBox_Theme.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.ComboBox_Theme.ForeColor = System.Drawing.Color.LightGray
            Me.ComboBox_Theme.FormattingEnabled = True
            Me.ComboBox_Theme.ItemHeight = 21
            Me.ComboBox_Theme.Items.AddRange(New Object() {"Midnight", "Light", "Evergreen", "Dark", "Amethyst", "Ember", "Linen", "Glacier"})
            Me.ComboBox_Theme.Location = New System.Drawing.Point(652, 4)
            Me.ComboBox_Theme.Name = "ComboBox_Theme"
            Me.ComboBox_Theme.Size = New System.Drawing.Size(164, 27)
            Me.ComboBox_Theme.TabIndex = 5
            '
            'TabPage_Sendto
            '
            Me.TabPage_Sendto.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.TabPage_Sendto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.TabPage_Sendto.Controls.Add(Me.Button_Sendto_Delete)
            Me.TabPage_Sendto.Controls.Add(Me.Button_Redo_Sendto)
            Me.TabPage_Sendto.Controls.Add(Me.Button_Undo_Sendto)
            Me.TabPage_Sendto.Controls.Add(Me.Button_SearchFolder)
            Me.TabPage_Sendto.Controls.Add(Me.Label_Description_Status)
            Me.TabPage_Sendto.Controls.Add(Me.Label_Directory_Status)
            Me.TabPage_Sendto.Controls.Add(Me.Button_Sendto_Add)
            Me.TabPage_Sendto.Controls.Add(Me.Label_Sendto_Directory)
            Me.TabPage_Sendto.Controls.Add(Me.Label_Sendto_Description)
            Me.TabPage_Sendto.Controls.Add(Me.TextBox_Sendto_Description)
            Me.TabPage_Sendto.Controls.Add(Me.TextBox_Sendto_Directory)
            Me.TabPage_Sendto.Controls.Add(Me.ListView_Sendto)
            Me.TabPage_Sendto.ForeColor = System.Drawing.Color.LightGray
            Me.TabPage_Sendto.Location = New System.Drawing.Point(4, 28)
            Me.TabPage_Sendto.Name = "TabPage_Sendto"
            Me.TabPage_Sendto.Size = New System.Drawing.Size(953, 550)
            Me.TabPage_Sendto.TabIndex = 2
            Me.TabPage_Sendto.Text = "Directory Manager"
            '
            'Button_Sendto_Delete
            '
            Me.Button_Sendto_Delete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Sendto_Delete.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Sendto_Delete.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Sendto_Delete.Enabled = False
            Me.Button_Sendto_Delete.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Sendto_Delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Sendto_Delete.ForeColor = System.Drawing.Color.Gainsboro
            Me.Button_Sendto_Delete.Location = New System.Drawing.Point(848, 509)
            Me.Button_Sendto_Delete.Name = "Button_Sendto_Delete"
            Me.Button_Sendto_Delete.Size = New System.Drawing.Size(94, 29)
            Me.Button_Sendto_Delete.TabIndex = 15
            Me.Button_Sendto_Delete.Text = "Delete"
            Me.Button_Sendto_Delete.UseVisualStyleBackColor = False
            '
            'Button_Redo_Sendto
            '
            Me.Button_Redo_Sendto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Redo_Sendto.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Redo_Sendto.BackgroundImage = CType(resources.GetObject("Button_Redo_Sendto.BackgroundImage"), System.Drawing.Image)
            Me.Button_Redo_Sendto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.Button_Redo_Sendto.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Redo_Sendto.Enabled = False
            Me.Button_Redo_Sendto.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Redo_Sendto.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Redo_Sendto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Redo_Sendto.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Redo_Sendto.Location = New System.Drawing.Point(803, 509)
            Me.Button_Redo_Sendto.Name = "Button_Redo_Sendto"
            Me.Button_Redo_Sendto.Size = New System.Drawing.Size(38, 29)
            Me.Button_Redo_Sendto.TabIndex = 14
            Me.Button_Redo_Sendto.UseVisualStyleBackColor = False
            '
            'Button_Undo_Sendto
            '
            Me.Button_Undo_Sendto.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Undo_Sendto.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Undo_Sendto.BackgroundImage = CType(resources.GetObject("Button_Undo_Sendto.BackgroundImage"), System.Drawing.Image)
            Me.Button_Undo_Sendto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.Button_Undo_Sendto.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Undo_Sendto.Enabled = False
            Me.Button_Undo_Sendto.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Undo_Sendto.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Undo_Sendto.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Undo_Sendto.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Undo_Sendto.Location = New System.Drawing.Point(758, 509)
            Me.Button_Undo_Sendto.Name = "Button_Undo_Sendto"
            Me.Button_Undo_Sendto.Size = New System.Drawing.Size(38, 29)
            Me.Button_Undo_Sendto.TabIndex = 13
            Me.Button_Undo_Sendto.UseVisualStyleBackColor = False
            '
            'Button_SearchFolder
            '
            Me.Button_SearchFolder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_SearchFolder.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_SearchFolder.BackgroundImage = Global.Winamp_Song_Sender.My.Resources.Resources.Search_24x24
            Me.Button_SearchFolder.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.Button_SearchFolder.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_SearchFolder.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_SearchFolder.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_SearchFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_SearchFolder.Font = New System.Drawing.Font("Segoe UI", 9.375!)
            Me.Button_SearchFolder.ForeColor = System.Drawing.Color.LightGray
            Me.Button_SearchFolder.Location = New System.Drawing.Point(805, 63)
            Me.Button_SearchFolder.Name = "Button_SearchFolder"
            Me.Button_SearchFolder.Size = New System.Drawing.Size(32, 28)
            Me.Button_SearchFolder.TabIndex = 5
            Me.Button_SearchFolder.UseVisualStyleBackColor = False
            '
            'Label_Description_Status
            '
            Me.Label_Description_Status.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label_Description_Status.AutoEllipsis = True
            Me.Label_Description_Status.Cursor = System.Windows.Forms.Cursors.Help
            Me.Label_Description_Status.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Description_Status.ForeColor = System.Drawing.Color.LightGray
            Me.Label_Description_Status.Location = New System.Drawing.Point(110, 39)
            Me.Label_Description_Status.Name = "Label_Description_Status"
            Me.Label_Description_Status.Size = New System.Drawing.Size(829, 22)
            Me.Label_Description_Status.TabIndex = 2
            Me.Label_Description_Status.Text = "..."
            '
            'Label_Directory_Status
            '
            Me.Label_Directory_Status.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label_Directory_Status.AutoEllipsis = True
            Me.Label_Directory_Status.Cursor = System.Windows.Forms.Cursors.Help
            Me.Label_Directory_Status.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Directory_Status.ForeColor = System.Drawing.Color.LightGray
            Me.Label_Directory_Status.Location = New System.Drawing.Point(110, 92)
            Me.Label_Directory_Status.Name = "Label_Directory_Status"
            Me.Label_Directory_Status.Size = New System.Drawing.Size(829, 22)
            Me.Label_Directory_Status.TabIndex = 6
            Me.Label_Directory_Status.Text = "..."
            '
            'Button_Sendto_Add
            '
            Me.Button_Sendto_Add.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Sendto_Add.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Sendto_Add.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Sendto_Add.Enabled = False
            Me.Button_Sendto_Add.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Sendto_Add.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Sendto_Add.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Sendto_Add.Font = New System.Drawing.Font("Segoe UI", 9.375!)
            Me.Button_Sendto_Add.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Sendto_Add.Location = New System.Drawing.Point(848, 62)
            Me.Button_Sendto_Add.Name = "Button_Sendto_Add"
            Me.Button_Sendto_Add.Size = New System.Drawing.Size(94, 30)
            Me.Button_Sendto_Add.TabIndex = 7
            Me.Button_Sendto_Add.Text = "Add"
            Me.Button_Sendto_Add.UseVisualStyleBackColor = False
            '
            'Label_Sendto_Directory
            '
            Me.Label_Sendto_Directory.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Sendto_Directory.ForeColor = System.Drawing.Color.LightGray
            Me.Label_Sendto_Directory.Location = New System.Drawing.Point(10, 66)
            Me.Label_Sendto_Directory.Name = "Label_Sendto_Directory"
            Me.Label_Sendto_Directory.Size = New System.Drawing.Size(95, 24)
            Me.Label_Sendto_Directory.TabIndex = 3
            Me.Label_Sendto_Directory.Text = "Directory"
            Me.Label_Sendto_Directory.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'Label_Sendto_Description
            '
            Me.Label_Sendto_Description.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Sendto_Description.ForeColor = System.Drawing.Color.LightGray
            Me.Label_Sendto_Description.Location = New System.Drawing.Point(10, 14)
            Me.Label_Sendto_Description.Name = "Label_Sendto_Description"
            Me.Label_Sendto_Description.Size = New System.Drawing.Size(86, 19)
            Me.Label_Sendto_Description.TabIndex = 0
            Me.Label_Sendto_Description.Text = "Description"
            Me.Label_Sendto_Description.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            '
            'TextBox_Sendto_Description
            '
            Me.TextBox_Sendto_Description.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TextBox_Sendto_Description.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.TextBox_Sendto_Description.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.TextBox_Sendto_Description.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.TextBox_Sendto_Description.ForeColor = System.Drawing.Color.LightGray
            Me.TextBox_Sendto_Description.Location = New System.Drawing.Point(110, 12)
            Me.TextBox_Sendto_Description.Name = "TextBox_Sendto_Description"
            Me.TextBox_Sendto_Description.Size = New System.Drawing.Size(831, 25)
            Me.TextBox_Sendto_Description.TabIndex = 1
            '
            'TextBox_Sendto_Directory
            '
            Me.TextBox_Sendto_Directory.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TextBox_Sendto_Directory.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.TextBox_Sendto_Directory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.TextBox_Sendto_Directory.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.TextBox_Sendto_Directory.ForeColor = System.Drawing.Color.LightGray
            Me.TextBox_Sendto_Directory.Location = New System.Drawing.Point(110, 64)
            Me.TextBox_Sendto_Directory.Name = "TextBox_Sendto_Directory"
            Me.TextBox_Sendto_Directory.Size = New System.Drawing.Size(688, 25)
            Me.TextBox_Sendto_Directory.TabIndex = 4
            '
            'ListView_Sendto
            '
            Me.ListView_Sendto.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.ListView_Sendto.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.ListView_Sendto.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader_Sendto_Index, Me.ColumnHeader_Sendto_TagName, Me.ColumnHeader_Sendto_Directory})
            Me.ListView_Sendto.ContextMenuStrip = Me.ContextMenu_Sendto
            Me.ListView_Sendto.Cursor = System.Windows.Forms.Cursors.Default
            Me.ListView_Sendto.Disable_Flickering = False
            Me.ListView_Sendto.Double_Buffer = False
            Me.ListView_Sendto.Enable_ProgressBar = False
            Me.ListView_Sendto.Enable_UndoRedo_Manager = False
            Me.ListView_Sendto.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.ListView_Sendto.ForeColor = System.Drawing.Color.LightGray
            Me.ListView_Sendto.FullRowSelect = True
            Me.ListView_Sendto.GridLineColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
            Me.ListView_Sendto.GridLines = True
            Me.ListView_Sendto.HideSelection = False
            Me.ListView_Sendto.ItemHighlightColor = System.Drawing.SystemColors.Highlight
            Me.ListView_Sendto.ItemNotFocusedHighlighColor = System.Drawing.SystemColors.MenuBar
            Me.ListView_Sendto.Location = New System.Drawing.Point(10, 121)
            Me.ListView_Sendto.Name = "ListView_Sendto"
            Me.ListView_Sendto.Percent = 0R
            Me.ListView_Sendto.Percent_Decimal = CType(2, Short)
            Me.ListView_Sendto.Percent_Font = New System.Drawing.Font("Segoe UI", 9.375!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ListView_Sendto.Percent_Forecolor = System.Drawing.Color.Black
            Me.ListView_Sendto.Percent_Text = "%"
            Me.ListView_Sendto.Percent_Text_Allignment = System.Drawing.StringAlignment.Center
            Me.ListView_Sendto.ProgressBar_BackColor = System.Drawing.Color.Red
            Me.ListView_Sendto.ProgressBar_BorderColor = System.Drawing.Color.LightGray
            Me.ListView_Sendto.Progressbar_Column = 0
            Me.ListView_Sendto.ProgressBar_FillColor1 = System.Drawing.Color.YellowGreen
            Me.ListView_Sendto.ProgressBar_FillColor2 = System.Drawing.Color.Gainsboro
            Me.ListView_Sendto.Size = New System.Drawing.Size(931, 374)
            Me.ListView_Sendto.TabIndex = 8
            Me.ListView_Sendto.UseCompatibleStateImageBehavior = False
            Me.ListView_Sendto.UseDefaultGridLines = False
            Me.ListView_Sendto.View = System.Windows.Forms.View.Details
            '
            'ColumnHeader_Sendto_Index
            '
            Me.ColumnHeader_Sendto_Index.Text = "Index"
            Me.ColumnHeader_Sendto_Index.Width = 63
            '
            'ColumnHeader_Sendto_TagName
            '
            Me.ColumnHeader_Sendto_TagName.Text = "Description"
            Me.ColumnHeader_Sendto_TagName.Width = 250
            '
            'ColumnHeader_Sendto_Directory
            '
            Me.ColumnHeader_Sendto_Directory.Text = "Directory"
            Me.ColumnHeader_Sendto_Directory.Width = 563
            '
            'TabPage_Monitor
            '
            Me.TabPage_Monitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.TabPage_Monitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
            Me.TabPage_Monitor.Controls.Add(Me.CheckBox_FileNamesOnly)
            Me.TabPage_Monitor.Controls.Add(Me.Label_Queue)
            Me.TabPage_Monitor.Controls.Add(Me.GroupBox_Destination)
            Me.TabPage_Monitor.Controls.Add(Me.Label1)
            Me.TabPage_Monitor.Controls.Add(Me.TextBox_Dir)
            Me.TabPage_Monitor.Controls.Add(Me.Label_Dir)
            Me.TabPage_Monitor.Controls.Add(Me.Button_Redo_Monitor)
            Me.TabPage_Monitor.Controls.Add(Me.Button_Undo_Monitor)
            Me.TabPage_Monitor.Controls.Add(Me.Label_Info_Value)
            Me.TabPage_Monitor.Controls.Add(Me.GroupBox_WACC)
            Me.TabPage_Monitor.Controls.Add(Me.Label_Title)
            Me.TabPage_Monitor.Controls.Add(Me.SongTitleLabel)
            Me.TabPage_Monitor.Controls.Add(Me.PictureBox_CoverArt)
            Me.TabPage_Monitor.Controls.Add(Me.TextBox_File)
            Me.TabPage_Monitor.Controls.Add(Me.Label_Status)
            Me.TabPage_Monitor.Controls.Add(Me.Label_File)
            Me.TabPage_Monitor.Controls.Add(Me.ListView_Monitor)
            Me.TabPage_Monitor.Controls.Add(Me.Button_Send)
            Me.TabPage_Monitor.ForeColor = System.Drawing.Color.LightGray
            Me.TabPage_Monitor.Location = New System.Drawing.Point(4, 28)
            Me.TabPage_Monitor.Name = "TabPage_Monitor"
            Me.TabPage_Monitor.Padding = New System.Windows.Forms.Padding(3)
            Me.TabPage_Monitor.Size = New System.Drawing.Size(953, 550)
            Me.TabPage_Monitor.TabIndex = 0
            Me.TabPage_Monitor.Text = "Main"
            '
            'Label1
            '
            Me.Label1.BackColor = System.Drawing.Color.Transparent
            Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label1.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label1.Location = New System.Drawing.Point(16, 107)
            Me.Label1.Name = "Label1"
            Me.Label1.Size = New System.Drawing.Size(38, 20)
            Me.Label1.TabIndex = 16
            Me.Label1.Text = "Info"
            Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'TextBox_Dir
            '
            Me.TextBox_Dir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TextBox_Dir.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.TextBox_Dir.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.TextBox_Dir.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.TextBox_Dir.ForeColor = System.Drawing.Color.LightGray
            Me.TextBox_Dir.Location = New System.Drawing.Point(56, 79)
            Me.TextBox_Dir.Name = "TextBox_Dir"
            Me.TextBox_Dir.ReadOnly = True
            Me.TextBox_Dir.Size = New System.Drawing.Size(878, 25)
            Me.TextBox_Dir.TabIndex = 15
            '
            'Label_Dir
            '
            Me.Label_Dir.BackColor = System.Drawing.Color.Transparent
            Me.Label_Dir.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Dir.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label_Dir.Location = New System.Drawing.Point(16, 81)
            Me.Label_Dir.Name = "Label_Dir"
            Me.Label_Dir.Size = New System.Drawing.Size(38, 20)
            Me.Label_Dir.TabIndex = 14
            Me.Label_Dir.Text = "Dir"
            Me.Label_Dir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Button_Redo_Monitor
            '
            Me.Button_Redo_Monitor.AccessibleName = "Redo"
            Me.Button_Redo_Monitor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Redo_Monitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Redo_Monitor.BackgroundImage = CType(resources.GetObject("Button_Redo_Monitor.BackgroundImage"), System.Drawing.Image)
            Me.Button_Redo_Monitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.Button_Redo_Monitor.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Redo_Monitor.Enabled = False
            Me.Button_Redo_Monitor.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Redo_Monitor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Redo_Monitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Redo_Monitor.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Redo_Monitor.Location = New System.Drawing.Point(783, 506)
            Me.Button_Redo_Monitor.Name = "Button_Redo_Monitor"
            Me.Button_Redo_Monitor.Size = New System.Drawing.Size(38, 29)
            Me.Button_Redo_Monitor.TabIndex = 12
            Me.Button_Redo_Monitor.UseVisualStyleBackColor = False
            '
            'Button_Undo_Monitor
            '
            Me.Button_Undo_Monitor.AccessibleName = "Undo"
            Me.Button_Undo_Monitor.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Undo_Monitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Undo_Monitor.BackgroundImage = CType(resources.GetObject("Button_Undo_Monitor.BackgroundImage"), System.Drawing.Image)
            Me.Button_Undo_Monitor.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
            Me.Button_Undo_Monitor.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Undo_Monitor.Enabled = False
            Me.Button_Undo_Monitor.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Undo_Monitor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Undo_Monitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Undo_Monitor.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Undo_Monitor.Location = New System.Drawing.Point(738, 506)
            Me.Button_Undo_Monitor.Name = "Button_Undo_Monitor"
            Me.Button_Undo_Monitor.Size = New System.Drawing.Size(38, 29)
            Me.Button_Undo_Monitor.TabIndex = 11
            Me.Button_Undo_Monitor.UseVisualStyleBackColor = False
            '
            'Label_Info_Value
            '
            Me.Label_Info_Value.BackColor = System.Drawing.Color.Transparent
            Me.Label_Info_Value.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Info_Value.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label_Info_Value.Location = New System.Drawing.Point(56, 107)
            Me.Label_Info_Value.Name = "Label_Info_Value"
            Me.Label_Info_Value.Size = New System.Drawing.Size(878, 20)
            Me.Label_Info_Value.TabIndex = 13
            Me.Label_Info_Value.Text = "..."
            Me.Label_Info_Value.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'GroupBox_WACC
            '
            Me.GroupBox_WACC.BackColor = System.Drawing.Color.Transparent
            Me.GroupBox_WACC.Controls.Add(Me.Label_TrackPosition)
            Me.GroupBox_WACC.Controls.Add(Me.Button_WACC_Pause)
            Me.GroupBox_WACC.Controls.Add(Me.Button_WACC_Stop)
            Me.GroupBox_WACC.Controls.Add(Me.Button_WACC_Play)
            Me.GroupBox_WACC.Controls.Add(Me.Button_WACC_Previous)
            Me.GroupBox_WACC.Controls.Add(Me.Button_WACC_Next)
            Me.GroupBox_WACC.Controls.Add(Me.GTrackBar_Volume)
            Me.GroupBox_WACC.Controls.Add(Me.GTrackBar_TrackPosition)
            Me.GroupBox_WACC.Controls.Add(Me.Label_Volume)
            Me.GroupBox_WACC.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.GroupBox_WACC.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GroupBox_WACC.ForeColor = System.Drawing.Color.LightGray
            Me.GroupBox_WACC.Location = New System.Drawing.Point(16, 135)
            Me.GroupBox_WACC.Name = "GroupBox_WACC"
            Me.GroupBox_WACC.Size = New System.Drawing.Size(488, 70)
            Me.GroupBox_WACC.TabIndex = 5
            Me.GroupBox_WACC.TabStop = False
            Me.GroupBox_WACC.Text = "Playback"
            '
            'Label_TrackPosition
            '
            Me.Label_TrackPosition.Font = New System.Drawing.Font("Segoe UI", 9.125!)
            Me.Label_TrackPosition.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_TrackPosition.Location = New System.Drawing.Point(397, 43)
            Me.Label_TrackPosition.Name = "Label_TrackPosition"
            Me.Label_TrackPosition.Size = New System.Drawing.Size(80, 22)
            Me.Label_TrackPosition.TabIndex = 10
            Me.Label_TrackPosition.Text = "00:00:00"
            Me.Label_TrackPosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            '
            'Button_WACC_Pause
            '
            Me.Button_WACC_Pause.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_WACC_Pause.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_WACC_Pause.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_WACC_Pause.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_WACC_Pause.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_WACC_Pause.ForeColor = System.Drawing.Color.LightGray
            Me.Button_WACC_Pause.Image = Global.Winamp_Song_Sender.My.Resources.Resources.WinAmp_Pause
            Me.Button_WACC_Pause.Location = New System.Drawing.Point(90, 27)
            Me.Button_WACC_Pause.Name = "Button_WACC_Pause"
            Me.Button_WACC_Pause.Size = New System.Drawing.Size(38, 27)
            Me.Button_WACC_Pause.TabIndex = 1
            Me.Button_WACC_Pause.UseVisualStyleBackColor = False
            '
            'Button_WACC_Stop
            '
            Me.Button_WACC_Stop.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_WACC_Stop.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_WACC_Stop.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_WACC_Stop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_WACC_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_WACC_Stop.ForeColor = System.Drawing.Color.LightGray
            Me.Button_WACC_Stop.Image = Global.Winamp_Song_Sender.My.Resources.Resources.WinAmp_Stop
            Me.Button_WACC_Stop.Location = New System.Drawing.Point(131, 27)
            Me.Button_WACC_Stop.Name = "Button_WACC_Stop"
            Me.Button_WACC_Stop.Size = New System.Drawing.Size(38, 27)
            Me.Button_WACC_Stop.TabIndex = 2
            Me.Button_WACC_Stop.UseVisualStyleBackColor = False
            '
            'Button_WACC_Play
            '
            Me.Button_WACC_Play.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_WACC_Play.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_WACC_Play.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_WACC_Play.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_WACC_Play.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_WACC_Play.ForeColor = System.Drawing.Color.LightGray
            Me.Button_WACC_Play.Image = Global.Winamp_Song_Sender.My.Resources.Resources.WinAmp_Play
            Me.Button_WACC_Play.Location = New System.Drawing.Point(49, 27)
            Me.Button_WACC_Play.Name = "Button_WACC_Play"
            Me.Button_WACC_Play.Size = New System.Drawing.Size(38, 27)
            Me.Button_WACC_Play.TabIndex = 0
            Me.Button_WACC_Play.UseVisualStyleBackColor = False
            '
            'Button_WACC_Previous
            '
            Me.Button_WACC_Previous.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_WACC_Previous.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_WACC_Previous.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_WACC_Previous.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_WACC_Previous.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_WACC_Previous.ForeColor = System.Drawing.Color.LightGray
            Me.Button_WACC_Previous.Image = Global.Winamp_Song_Sender.My.Resources.Resources.WinAmp_Previous
            Me.Button_WACC_Previous.Location = New System.Drawing.Point(8, 27)
            Me.Button_WACC_Previous.Name = "Button_WACC_Previous"
            Me.Button_WACC_Previous.Size = New System.Drawing.Size(38, 27)
            Me.Button_WACC_Previous.TabIndex = 3
            Me.Button_WACC_Previous.UseVisualStyleBackColor = False
            '
            'Button_WACC_Next
            '
            Me.Button_WACC_Next.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_WACC_Next.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_WACC_Next.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_WACC_Next.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_WACC_Next.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_WACC_Next.ForeColor = System.Drawing.Color.LightGray
            Me.Button_WACC_Next.Image = Global.Winamp_Song_Sender.My.Resources.Resources.WinAmp_Next
            Me.Button_WACC_Next.Location = New System.Drawing.Point(172, 27)
            Me.Button_WACC_Next.Name = "Button_WACC_Next"
            Me.Button_WACC_Next.Size = New System.Drawing.Size(38, 27)
            Me.Button_WACC_Next.TabIndex = 4
            Me.Button_WACC_Next.UseVisualStyleBackColor = False
            '
            'GTrackBar_Volume
            '
            Me.GTrackBar_Volume.AccessibleName = "Winamp volume"
            Me.GTrackBar_Volume.ArrowColorDown = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.ArrowColorHover = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.ArrowColorUp = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.GTrackBar_Volume.BrushDirection = System.Drawing.Drawing2D.LinearGradientMode.Vertical
            Me.GTrackBar_Volume.BrushStyle = gTrackBar.gTrackBar.eBrushStyle.Linear
            Me.GTrackBar_Volume.ChangeLarge = 5
            Me.GTrackBar_Volume.ChangeSmall = 2
            ColorPack4.Border = System.Drawing.Color.Black
            ColorPack4.Face = System.Drawing.Color.Black
            ColorPack4.Highlight = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(126, Byte), Integer))
            Me.GTrackBar_Volume.ColorDown = ColorPack4
            ColorPack5.Border = System.Drawing.Color.Black
            ColorPack5.Face = System.Drawing.Color.Black
            ColorPack5.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.ColorHover = ColorPack5
            ColorPack6.Border = System.Drawing.Color.Black
            ColorPack6.Face = System.Drawing.Color.Black
            ColorPack6.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.ColorUp = ColorPack6
            Me.GTrackBar_Volume.Cursor = System.Windows.Forms.Cursors.Hand
            Me.GTrackBar_Volume.FloatValue = False
            Me.GTrackBar_Volume.JumpToMouse = True
            Me.GTrackBar_Volume.Label = ""
            Me.GTrackBar_Volume.LabelColor = System.Drawing.Color.LightGray
            Me.GTrackBar_Volume.Location = New System.Drawing.Point(220, 14)
            Me.GTrackBar_Volume.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
            Me.GTrackBar_Volume.MaxValue = 100
            Me.GTrackBar_Volume.Name = "GTrackBar_Volume"
            Me.GTrackBar_Volume.ShowFocus = False
            Me.GTrackBar_Volume.Size = New System.Drawing.Size(174, 26)
            ColorLinearGradient2.ColorA = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            ColorLinearGradient2.ColorB = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.GTrackBar_Volume.SliderColorLow = ColorLinearGradient2
            Me.GTrackBar_Volume.SliderHighlightPt = CType(resources.GetObject("GTrackBar_Volume.SliderHighlightPt"), System.Drawing.PointF)
            Me.GTrackBar_Volume.SliderShape = gTrackBar.gTrackBar.eShape.Rectangle
            Me.GTrackBar_Volume.SliderSize = New System.Drawing.Size(7, 13)
            Me.GTrackBar_Volume.SliderWidthHigh = 4.0!
            Me.GTrackBar_Volume.SliderWidthLow = 4.0!
            Me.GTrackBar_Volume.TabIndex = 11
            Me.GTrackBar_Volume.TickThickness = 1.0!
            Me.GTrackBar_Volume.UpDownShow = False
            Me.GTrackBar_Volume.Value = 0
            Me.GTrackBar_Volume.ValueAdjusted = 0!
            Me.GTrackBar_Volume.ValueBoxBackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.GTrackBar_Volume.ValueBoxBorder = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_Volume.ValueBoxFont = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GTrackBar_Volume.ValueBoxFontColor = System.Drawing.Color.LightGray
            Me.GTrackBar_Volume.ValueBoxShape = gTrackBar.gTrackBar.eShape.Ellipse
            Me.GTrackBar_Volume.ValueDivisor = gTrackBar.gTrackBar.eValueDivisor.e1
            Me.GTrackBar_Volume.ValueStrFormat = Nothing
            '
            'GTrackBar_TrackPosition
            '
            Me.GTrackBar_TrackPosition.AccessibleName = "Playback position"
            Me.GTrackBar_TrackPosition.ArrowColorDown = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.ArrowColorHover = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.ArrowColorUp = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.GTrackBar_TrackPosition.BrushDirection = System.Drawing.Drawing2D.LinearGradientMode.Vertical
            Me.GTrackBar_TrackPosition.BrushStyle = gTrackBar.gTrackBar.eBrushStyle.Linear
            Me.GTrackBar_TrackPosition.ChangeLarge = 10000
            Me.GTrackBar_TrackPosition.ChangeSmall = 5000
            ColorPack7.Border = System.Drawing.Color.Black
            ColorPack7.Face = System.Drawing.Color.Black
            ColorPack7.Highlight = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(123, Byte), Integer), CType(CType(126, Byte), Integer))
            Me.GTrackBar_TrackPosition.ColorDown = ColorPack7
            ColorPack8.Border = System.Drawing.Color.Black
            ColorPack8.Face = System.Drawing.Color.Black
            ColorPack8.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.ColorHover = ColorPack8
            ColorPack9.Border = System.Drawing.Color.Black
            ColorPack9.Face = System.Drawing.Color.Black
            ColorPack9.Highlight = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.ColorUp = ColorPack9
            Me.GTrackBar_TrackPosition.Cursor = System.Windows.Forms.Cursors.Hand
            Me.GTrackBar_TrackPosition.FloatValue = False
            Me.GTrackBar_TrackPosition.JumpToMouse = True
            Me.GTrackBar_TrackPosition.Label = ""
            Me.GTrackBar_TrackPosition.LabelColor = System.Drawing.Color.LightGray
            Me.GTrackBar_TrackPosition.Location = New System.Drawing.Point(220, 40)
            Me.GTrackBar_TrackPosition.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
            Me.GTrackBar_TrackPosition.MaxValue = 100
            Me.GTrackBar_TrackPosition.Name = "GTrackBar_TrackPosition"
            Me.GTrackBar_TrackPosition.ShowFocus = False
            Me.GTrackBar_TrackPosition.Size = New System.Drawing.Size(174, 26)
            ColorLinearGradient3.ColorA = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            ColorLinearGradient3.ColorB = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(147, Byte), Integer), CType(CType(58, Byte), Integer))
            Me.GTrackBar_TrackPosition.SliderColorLow = ColorLinearGradient3
            Me.GTrackBar_TrackPosition.SliderHighlightPt = CType(resources.GetObject("GTrackBar_TrackPosition.SliderHighlightPt"), System.Drawing.PointF)
            Me.GTrackBar_TrackPosition.SliderShape = gTrackBar.gTrackBar.eShape.Rectangle
            Me.GTrackBar_TrackPosition.SliderSize = New System.Drawing.Size(29, 10)
            Me.GTrackBar_TrackPosition.SliderWidthHigh = 4.0!
            Me.GTrackBar_TrackPosition.SliderWidthLow = 4.0!
            Me.GTrackBar_TrackPosition.TabIndex = 10
            Me.GTrackBar_TrackPosition.TickThickness = 1.0!
            Me.GTrackBar_TrackPosition.UpDownShow = False
            Me.GTrackBar_TrackPosition.Value = 0
            Me.GTrackBar_TrackPosition.ValueAdjusted = 0!
            Me.GTrackBar_TrackPosition.ValueBoxBackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.GTrackBar_TrackPosition.ValueBoxBorder = System.Drawing.Color.DarkSeaGreen
            Me.GTrackBar_TrackPosition.ValueBoxFont = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.GTrackBar_TrackPosition.ValueBoxFontColor = System.Drawing.Color.LightGray
            Me.GTrackBar_TrackPosition.ValueBoxShape = gTrackBar.gTrackBar.eShape.Ellipse
            Me.GTrackBar_TrackPosition.ValueDivisor = gTrackBar.gTrackBar.eValueDivisor.e1
            Me.GTrackBar_TrackPosition.ValueStrFormat = Nothing
            '
            'Label_Volume
            '
            Me.Label_Volume.BackColor = System.Drawing.Color.Transparent
            Me.Label_Volume.Font = New System.Drawing.Font("Segoe UI", 9.125!)
            Me.Label_Volume.ForeColor = System.Drawing.Color.DarkSeaGreen
            Me.Label_Volume.Location = New System.Drawing.Point(397, 18)
            Me.Label_Volume.Name = "Label_Volume"
            Me.Label_Volume.Size = New System.Drawing.Size(80, 22)
            Me.Label_Volume.TabIndex = 11
            Me.Label_Volume.Text = "0%"
            Me.Label_Volume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label_Title
            '
            Me.Label_Title.BackColor = System.Drawing.Color.Transparent
            Me.Label_Title.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Title.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label_Title.Location = New System.Drawing.Point(10, 20)
            Me.Label_Title.Name = "Label_Title"
            Me.Label_Title.Size = New System.Drawing.Size(38, 19)
            Me.Label_Title.TabIndex = 0
            Me.Label_Title.Text = "Title"
            Me.Label_Title.TextAlign = System.Drawing.ContentAlignment.MiddleRight
            Me.Label_Title.Visible = False
            '
            'PictureBox_CoverArt
            '
            Me.PictureBox_CoverArt.AccessibleName = "Current song cover art"
            Me.PictureBox_CoverArt.AccessibleDescription = "Click to enlarge the current cover art."
            Me.PictureBox_CoverArt.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left
            Me.PictureBox_CoverArt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.PictureBox_CoverArt.Location = New System.Drawing.Point(16, 10)
            Me.PictureBox_CoverArt.Name = "PictureBox_CoverArt"
            Me.PictureBox_CoverArt.Size = New System.Drawing.Size(112, 112)
            Me.PictureBox_CoverArt.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
            Me.PictureBox_CoverArt.TabStop = False
            Me.PictureBox_CoverArt.Visible = False
            '
            'SongTitleLabel
            '
            Me.SongTitleLabel.AccessibleName = "Current song title"
            Me.SongTitleLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.SongTitleLabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.SongTitleLabel.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
            Me.SongTitleLabel.ForeColor = System.Drawing.Color.LightGray
            Me.SongTitleLabel.Location = New System.Drawing.Point(16, 10)
            Me.SongTitleLabel.Name = "SongTitleLabel"
            Me.SongTitleLabel.RightToLeft = System.Windows.Forms.RightToLeft.No
            Me.SongTitleLabel.Size = New System.Drawing.Size(918, 35)
            Me.SongTitleLabel.TabIndex = 1
            '
            'TextBox_File
            '
            Me.TextBox_File.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.TextBox_File.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.TextBox_File.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.TextBox_File.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.TextBox_File.ForeColor = System.Drawing.Color.LightGray
            Me.TextBox_File.Location = New System.Drawing.Point(56, 52)
            Me.TextBox_File.Name = "TextBox_File"
            Me.TextBox_File.ReadOnly = True
            Me.TextBox_File.Size = New System.Drawing.Size(878, 25)
            Me.TextBox_File.TabIndex = 3
            '
            'Label_Status
            '
            Me.Label_Status.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Label_Status.BackColor = System.Drawing.Color.Transparent
            Me.Label_Status.Cursor = System.Windows.Forms.Cursors.Help
            Me.Label_Status.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_Status.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label_Status.Location = New System.Drawing.Point(16, 505)
            Me.Label_Status.Name = "Label_Status"
            Me.Label_Status.Size = New System.Drawing.Size(714, 32)
            Me.Label_Status.TabIndex = 4
            Me.Label_Status.Text = "..."
            Me.Label_Status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'Label_File
            '
            Me.Label_File.BackColor = System.Drawing.Color.Transparent
            Me.Label_File.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.Label_File.ForeColor = System.Drawing.Color.Gainsboro
            Me.Label_File.Location = New System.Drawing.Point(16, 55)
            Me.Label_File.Name = "Label_File"
            Me.Label_File.Size = New System.Drawing.Size(38, 20)
            Me.Label_File.TabIndex = 2
            Me.Label_File.Text = "File"
            Me.Label_File.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            '
            'ListView_Monitor
            '
            Me.ListView_Monitor.Activation = System.Windows.Forms.ItemActivation.OneClick
            Me.ListView_Monitor.AllowDrop = True
            Me.ListView_Monitor.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.ListView_Monitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.ListView_Monitor.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader_Monitor_Index, Me.ColumnHeader_Monitor_Song, Me.ColumnHeader_Monitor_Sendto})
            Me.ListView_Monitor.ContextMenuStrip = Me.ContextMenu_Monitor
            Me.ListView_Monitor.Cursor = System.Windows.Forms.Cursors.Default
            Me.ListView_Monitor.Disable_Flickering = False
            Me.ListView_Monitor.Double_Buffer = True
            Me.ListView_Monitor.Enable_ProgressBar = False
            Me.ListView_Monitor.Enable_UndoRedo_Manager = False
            Me.ListView_Monitor.Font = New System.Drawing.Font("Segoe UI", 10.125!)
            Me.ListView_Monitor.ForeColor = System.Drawing.Color.LightGray
            Me.ListView_Monitor.FullRowSelect = True
            Me.ListView_Monitor.GridLineColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
            Me.ListView_Monitor.GridLines = True
            Me.ListView_Monitor.HideSelection = False
            Me.ListView_Monitor.ItemHighlightColor = System.Drawing.SystemColors.Highlight
            Me.ListView_Monitor.ItemNotFocusedHighlighColor = System.Drawing.SystemColors.MenuBar
            Me.ListView_Monitor.Location = New System.Drawing.Point(16, 292)
            Me.ListView_Monitor.Name = "ListView_Monitor"
            Me.ListView_Monitor.Percent = 0R
            Me.ListView_Monitor.Percent_Decimal = CType(2, Short)
            Me.ListView_Monitor.Percent_Font = New System.Drawing.Font("Segoe UI", 9.375!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
            Me.ListView_Monitor.Percent_Forecolor = System.Drawing.Color.Black
            Me.ListView_Monitor.Percent_Text = "%"
            Me.ListView_Monitor.Percent_Text_Allignment = System.Drawing.StringAlignment.Center
            Me.ListView_Monitor.ProgressBar_BackColor = System.Drawing.Color.Red
            Me.ListView_Monitor.ProgressBar_BorderColor = System.Drawing.Color.LightGray
            Me.ListView_Monitor.Progressbar_Column = 0
            Me.ListView_Monitor.ProgressBar_FillColor1 = System.Drawing.Color.YellowGreen
            Me.ListView_Monitor.ProgressBar_FillColor2 = System.Drawing.Color.Gainsboro
            Me.ListView_Monitor.ShowGroups = False
            Me.ListView_Monitor.Size = New System.Drawing.Size(918, 199)
            Me.ListView_Monitor.TabIndex = 8
            Me.ListView_Monitor.UseCompatibleStateImageBehavior = False
            Me.ListView_Monitor.UseDefaultGridLines = False
            Me.ListView_Monitor.View = System.Windows.Forms.View.Details
            '
            'ColumnHeader_Monitor_Index
            '
            Me.ColumnHeader_Monitor_Index.Text = "Index"
            '
            'ColumnHeader_Monitor_Song
            '
            Me.ColumnHeader_Monitor_Song.Text = "File"
            Me.ColumnHeader_Monitor_Song.Width = 585
            '
            'ColumnHeader_Monitor_Sendto
            '
            Me.ColumnHeader_Monitor_Sendto.Text = "Destination"
            Me.ColumnHeader_Monitor_Sendto.Width = 245
            '
            'Button_Send
            '
            Me.Button_Send.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
            Me.Button_Send.BackColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
            Me.Button_Send.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_Send.Enabled = False
            Me.Button_Send.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_Send.FlatAppearance.MouseDownBackColor = System.Drawing.Color.YellowGreen
            Me.Button_Send.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_Send.Font = New System.Drawing.Font("Segoe UI", 9.375!)
            Me.Button_Send.ForeColor = System.Drawing.Color.LightGray
            Me.Button_Send.Location = New System.Drawing.Point(828, 505)
            Me.Button_Send.Name = "Button_Send"
            Me.Button_Send.Size = New System.Drawing.Size(106, 32)
            Me.Button_Send.TabIndex = 9
            Me.Button_Send.Text = "Send"
            Me.Button_Send.UseVisualStyleBackColor = False
            '
            'TabControl1
            '
            Me.TabControl1.Controls.Add(Me.TabPage_Monitor)
            Me.TabControl1.Controls.Add(Me.TabPage_Sendto)
            Me.TabControl1.Controls.Add(Me.TabPage_Options)
            Me.TabControl1.Controls.Add(Me.TabPage_About)
            Me.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill
            Me.TabControl1.Location = New System.Drawing.Point(0, 0)
            Me.TabControl1.Name = "TabControl1"
            Me.TabControl1.Padding = New System.Drawing.Point(14, 5)
            Me.TabControl1.SelectedIndex = 0
            Me.TabControl1.Size = New System.Drawing.Size(961, 582)
            Me.TabControl1.TabIndex = 0
            '
            'Panel_Compact
            '
            Me.Panel_Compact.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.Panel_Compact.Dock = System.Windows.Forms.DockStyle.Fill
            Me.Panel_Compact.Location = New System.Drawing.Point(0, 0)
            Me.Panel_Compact.Name = "Panel_Compact"
            Me.Panel_Compact.Size = New System.Drawing.Size(961, 582)
            Me.Panel_Compact.TabIndex = 1
            Me.Panel_Compact.Visible = False
            '
            'Panel_WindowOptions
            '
            Me.Panel_WindowOptions.BackColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(62, Byte), Integer), CType(CType(66, Byte), Integer))
            Me.Panel_WindowOptions.Controls.Add(Me.CheckBox_TopMost)
            Me.Panel_WindowOptions.Controls.Add(Me.Button_CompactMode)
            Me.Panel_WindowOptions.Controls.Add(Me.Button_DisableCompactMode)
            Me.Panel_WindowOptions.Controls.Add(Me.Label_ControllerLayout)
            Me.Panel_WindowOptions.Controls.Add(Me.ComboBox_ControllerLayout)
            Me.Panel_WindowOptions.Controls.Add(Me.Label_Theme)
            Me.Panel_WindowOptions.Controls.Add(Me.ComboBox_Theme)
            Me.Panel_WindowOptions.Controls.Add(Me.CheckBox_ShowDetails)
            Me.Panel_WindowOptions.Dock = System.Windows.Forms.DockStyle.Bottom
            Me.Panel_WindowOptions.Location = New System.Drawing.Point(0, 582)
            Me.Panel_WindowOptions.Name = "Panel_WindowOptions"
            Me.Panel_WindowOptions.Size = New System.Drawing.Size(961, 34)
            Me.Panel_WindowOptions.TabIndex = 2
            '
            'CheckBox_TopMost
            '
            Me.CheckBox_TopMost.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_TopMost.ForeColor = System.Drawing.Color.Gainsboro
            Me.CheckBox_TopMost.Location = New System.Drawing.Point(12, 5)
            Me.CheckBox_TopMost.Name = "CheckBox_TopMost"
            Me.CheckBox_TopMost.Size = New System.Drawing.Size(150, 24)
            Me.CheckBox_TopMost.TabIndex = 0
            Me.CheckBox_TopMost.Text = "Top Most Window"
            Me.CheckBox_TopMost.UseVisualStyleBackColor = False
            '
            'Button_CompactMode
            '
            Me.Button_CompactMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer))
            Me.Button_CompactMode.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_CompactMode.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_CompactMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_CompactMode.ForeColor = System.Drawing.Color.Gainsboro
            Me.Button_CompactMode.Location = New System.Drawing.Point(166, 3)
            Me.Button_CompactMode.Name = "Button_CompactMode"
            Me.Button_CompactMode.Size = New System.Drawing.Size(150, 28)
            Me.Button_CompactMode.TabIndex = 1
            Me.Button_CompactMode.Text = "Compact mode"
            Me.Button_CompactMode.UseVisualStyleBackColor = False
            '
            'Button_DisableCompactMode
            '
            Me.Button_DisableCompactMode.AccessibleName = "Disable compact mode"
            Me.Button_DisableCompactMode.BackColor = System.Drawing.Color.FromArgb(CType(CType(24, Byte), Integer), CType(CType(24, Byte), Integer), CType(CType(26, Byte), Integer))
            Me.Button_DisableCompactMode.Cursor = System.Windows.Forms.Cursors.Hand
            Me.Button_DisableCompactMode.FlatAppearance.BorderColor = System.Drawing.Color.DarkSeaGreen
            Me.Button_DisableCompactMode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            Me.Button_DisableCompactMode.ForeColor = System.Drawing.Color.Gainsboro
            Me.Button_DisableCompactMode.Location = New System.Drawing.Point(166, 3)
            Me.Button_DisableCompactMode.Name = "Button_DisableCompactMode"
            Me.Button_DisableCompactMode.Size = New System.Drawing.Size(68, 28)
            Me.Button_DisableCompactMode.TabIndex = 1
            Me.Button_DisableCompactMode.Text = "Expand"
            Me.Button_DisableCompactMode.UseVisualStyleBackColor = False
            Me.Button_DisableCompactMode.Visible = False
            '
            'CheckBox_ShowDetails
            '
            Me.CheckBox_ShowDetails.AccessibleDescription = "Show the file name, directory and audio information on Main."
            Me.CheckBox_ShowDetails.Cursor = System.Windows.Forms.Cursors.Hand
            Me.CheckBox_ShowDetails.Location = New System.Drawing.Point(830, 5)
            Me.CheckBox_ShowDetails.Name = "CheckBox_ShowDetails"
            Me.CheckBox_ShowDetails.Size = New System.Drawing.Size(125, 24)
            Me.CheckBox_ShowDetails.TabIndex = 6
            Me.CheckBox_ShowDetails.Text = "Show details"
            Me.CheckBox_ShowDetails.UseVisualStyleBackColor = True
            '
            'Main
            '
            Me.AutoScaleDimensions = New System.Drawing.SizeF(96.0!, 96.0!)
            Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
            Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
            Me.ClientSize = New System.Drawing.Size(961, 616)
            Me.Controls.Add(Me.TabControl1)
            Me.Controls.Add(Me.Panel_Compact)
            Me.Controls.Add(Me.Panel_WindowOptions)
            Me.DoubleBuffered = True
            Me.Font = New System.Drawing.Font("Segoe UI", 9.375!)
            Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
            Me.MinimumSize = New System.Drawing.Size(977, 587)
            Me.Name = "Main"
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.Text = "Winamp Song Sender"
            Me.ContextMenu_Monitor.ResumeLayout(False)
            Me.ContextMenu_Sendto.ResumeLayout(False)
            Me.TabPage_About.ResumeLayout(False)
            CType(Me.PictureBox_About, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage_Options.ResumeLayout(False)
            Me.TabPage_Options.PerformLayout()
            Me.GroupBox_NotificationSounds.ResumeLayout(False)
            Me.GroupBox_NotificationSounds.PerformLayout()
            Me.GroupBox_OptionsFile.ResumeLayout(False)
            Me.GroupBox_OptionsFile.PerformLayout()
            Me.GroupBox_Hotkeys.ResumeLayout(False)
            Me.GroupBox_Hotkeys.PerformLayout()
            Me.GroupBox_OptionsOther.ResumeLayout(False)
            Me.GroupBox_OptionsOther.PerformLayout()
            CType(Me.PictureBox_GridlineColor, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox_OptionsMonitor.ResumeLayout(False)
            Me.GroupBox_OptionsMonitor.PerformLayout()
            CType(Me.NumericUpDown_MonitorInterval, System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.NumericUpDown_RecoverInterval, System.ComponentModel.ISupportInitialize).EndInit()
            Me.GroupBox_Destination.ResumeLayout(False)
            Me.TabPage_Sendto.ResumeLayout(False)
            Me.TabPage_Sendto.PerformLayout()
            CType(Me.PictureBox_CoverArt, System.ComponentModel.ISupportInitialize).EndInit()
            Me.TabPage_Monitor.ResumeLayout(False)
            Me.TabPage_Monitor.PerformLayout()
            Me.GroupBox_WACC.ResumeLayout(False)
            Me.TabControl1.ResumeLayout(False)
            Me.Panel_WindowOptions.ResumeLayout(False)
            Me.ResumeLayout(False)

        End Sub
        Friend WithEvents ContextMenu_Monitor As System.Windows.Forms.ContextMenuStrip
        Friend WithEvents MenuItem_Monitor_Delete As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents ContextMenu_Sendto As System.Windows.Forms.ContextMenuStrip
        Friend WithEvents MenuItem_Sendto_Delete As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents VistaFolderBrowserDialog1 As Ookii.Dialogs.WinForms.VistaFolderBrowserDialog
        Friend WithEvents MenuItem_Monitor_Explorer As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents MenuItem_Sendto_Explorer As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents ColorDialog1 As System.Windows.Forms.ColorDialog
        Friend WithEvents MenuItem_Monitor_ChangeDirectory As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents MenuItem_Monitor_Copy As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents MenuItem_Monitor_Clear As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents Label_About_Version As System.Windows.Forms.Label
        Friend WithEvents Label_About_Copyrigth As System.Windows.Forms.Label
        Friend WithEvents Label_About_Autor As System.Windows.Forms.Label
        Friend WithEvents LinkLabel_WinAmp As System.Windows.Forms.LinkLabel
        Friend WithEvents LinkLabel_GitHub As System.Windows.Forms.LinkLabel
        Friend WithEvents PictureBox_About As Global.Winamp_Song_Sender.Appearance.ThemedPictureBox
        Friend WithEvents GroupBox_OptionsFile As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents CheckBox_Make_Dirs As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_Overwrite_Files As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents GroupBox_Hotkeys As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents ComboBox_Hotkey_AddSong As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents Label_Hotkey_AddSong As System.Windows.Forms.Label
        Friend WithEvents Label_Hotkey_Next As System.Windows.Forms.Label
        Friend WithEvents Label_Hotkey_Previous As System.Windows.Forms.Label
        Friend WithEvents Label_Hotkey_Stop As System.Windows.Forms.Label
        Friend WithEvents Label_Hotkey_Play As System.Windows.Forms.Label
        Friend WithEvents ComboBox_Hotkey_Play As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents ComboBox_Hotkey_Stop As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents ComboBox_Hotkey_Previous As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents ComboBox_Hotkey_Next As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents ComboBox_Hotkey_Pause As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents Label_Hotkey_Pause As System.Windows.Forms.Label
        Friend WithEvents GroupBox_OptionsOther As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents PictureBox_GridlineColor As Global.Winamp_Song_Sender.Appearance.ThemedPictureBox
        Friend WithEvents Label_GridlineColor As System.Windows.Forms.Label
        Friend WithEvents Label_Theme As System.Windows.Forms.Label
        Friend WithEvents Label_ControllerLayout As System.Windows.Forms.Label
        Friend WithEvents ComboBox_ControllerLayout As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents GroupBox_Destination As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents Label_Queue As System.Windows.Forms.Label
        Friend WithEvents CheckBox_FileNamesOnly As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents ComboBox_Theme As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents CheckBox_HideGridLines As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_ShowCoverArt As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_SnapWindow As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_Save_Options As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents GroupBox_NotificationSounds As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents CheckBox_AdvanceOnSeekEnd As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents GroupBox_OptionsMonitor As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents Label_MonitorInterval_Value As System.Windows.Forms.Label
        Friend WithEvents Label_Options_Volume_Indicator As System.Windows.Forms.Label
        Friend WithEvents NumericUpDown_MonitorInterval As Global.Winamp_Song_Sender.Appearance.ThemedNumericUpDown
        Friend WithEvents TrackBar_Options_Volume As Global.Winamp_Song_Sender.Appearance.PlaybackTrackBar
        Friend WithEvents Label_MonitorInterval_description As System.Windows.Forms.Label
        Friend WithEvents Label_RecoverInterval_Value As System.Windows.Forms.Label
        Friend WithEvents Label_Options_Volume As System.Windows.Forms.Label
        Friend WithEvents NumericUpDown_RecoverInterval As Global.Winamp_Song_Sender.Appearance.ThemedNumericUpDown
        Friend WithEvents CheckBox_Play_Sound_Error As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents Label_RecoverInterval_Description As System.Windows.Forms.Label
        Friend WithEvents CheckBox_Focus_WinAmp As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_Play_Sound_Success As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_CloseWinAmp As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_Show_Description As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents Button_SearchFolder As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Label_Description_Status As System.Windows.Forms.Label
        Friend WithEvents Label_Directory_Status As System.Windows.Forms.Label
        Friend WithEvents Button_Sendto_Add As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Label_Sendto_Directory As System.Windows.Forms.Label
        Friend WithEvents Label_Sendto_Description As System.Windows.Forms.Label
        Friend WithEvents TextBox_Sendto_Description As Global.Winamp_Song_Sender.Appearance.ThemedTextBox
        Friend WithEvents TextBox_Sendto_Directory As Global.Winamp_Song_Sender.Appearance.ThemedTextBox
        Friend WithEvents ListView_Sendto As Winamp_Song_Sender.ListView_Elektro
        Friend WithEvents ColumnHeader_Sendto_Index As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader_Sendto_TagName As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader_Sendto_Directory As System.Windows.Forms.ColumnHeader
        Friend WithEvents Button_Redo_Monitor As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_Undo_Monitor As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents GroupBox_WACC As Global.Winamp_Song_Sender.Appearance.ThemedGroupBox
        Friend WithEvents Label_Volume As Global.Winamp_Song_Sender.Appearance.ThemedPlaybackLabel
        Friend WithEvents Label_TrackPosition As Global.Winamp_Song_Sender.Appearance.ThemedPlaybackLabel
        Friend WithEvents Button_WACC_Pause As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_WACC_Stop As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_WACC_Play As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_WACC_Previous As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_WACC_Next As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents GTrackBar_Volume As Global.Winamp_Song_Sender.Appearance.PlaybackTrackBar
        Friend WithEvents GTrackBar_TrackPosition As Global.Winamp_Song_Sender.Appearance.PlaybackTrackBar
        Friend WithEvents Label_Title As System.Windows.Forms.Label
        Friend WithEvents SongTitleLabel As Global.Winamp_Song_Sender.Appearance.ScrollingTitleLabel
        Friend WithEvents PictureBox_CoverArt As Global.Winamp_Song_Sender.Appearance.ThemedPictureBox
        Friend WithEvents TextBox_File As Global.Winamp_Song_Sender.Appearance.ThemedTextBox
        Friend WithEvents Label_Status As System.Windows.Forms.Label
        Friend WithEvents Label_File As System.Windows.Forms.Label
        Friend WithEvents Button_Add_Song As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents ListView_Monitor As Winamp_Song_Sender.ListView_Elektro
        Friend WithEvents ColumnHeader_Monitor_Index As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader_Monitor_Song As System.Windows.Forms.ColumnHeader
        Friend WithEvents ColumnHeader_Monitor_Sendto As System.Windows.Forms.ColumnHeader
        Friend WithEvents Button_Send As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents ComboBox_Sendto As Global.Winamp_Song_Sender.Appearance.ThemedComboBox
        Friend WithEvents TabControl1 As Global.Winamp_Song_Sender.Appearance.ThemedTabControl
        Friend WithEvents CheckBox_ShowDetails As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents CheckBox_TopMost As Global.Winamp_Song_Sender.Appearance.ThemedCheckBox
        Friend WithEvents Button_CompactMode As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_DisableCompactMode As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Label_Info_Value As System.Windows.Forms.Label
        Friend WithEvents TextBox_Dir As Global.Winamp_Song_Sender.Appearance.ThemedTextBox
        Friend WithEvents Label_Dir As System.Windows.Forms.Label
        Friend WithEvents Label1 As System.Windows.Forms.Label
        Friend WithEvents Button_Sendto_Delete As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_Redo_Sendto As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents Button_Undo_Sendto As Global.Winamp_Song_Sender.Appearance.ThemedButton
        Friend WithEvents TabPage_About As Appearance.BufferedTabPage
        Friend WithEvents TabPage_Options As Appearance.BufferedTabPage
        Friend WithEvents TabPage_Sendto As Appearance.BufferedTabPage
        Friend WithEvents TabPage_Monitor As Appearance.BufferedTabPage
        Friend WithEvents Panel_Compact As Appearance.BufferedPanel
        Friend WithEvents Panel_WindowOptions As Appearance.BufferedPanel
    End Class

End Namespace
