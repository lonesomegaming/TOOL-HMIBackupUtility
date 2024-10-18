namespace BackupExtractor
{
    partial class BackupTool
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BackupTool));
            this.tabControl = new System.Windows.Forms.TabControl();
            this.mainTab = new System.Windows.Forms.TabPage();
            this.checkBoxLabel = new System.Windows.Forms.Label();
            this.optionalCheckBoxes = new System.Windows.Forms.Panel();
            this.coCheckBox = new System.Windows.Forms.CheckBox();
            this.gpCheckBox = new System.Windows.Forms.CheckBox();
            this.cmCheckBox = new System.Windows.Forms.CheckBox();
            this.repoLabel = new System.Windows.Forms.Label();
            this.repoLocation = new System.Windows.Forms.TextBox();
            this.backupLabel = new System.Windows.Forms.Label();
            this.backupName = new System.Windows.Forms.TextBox();
            this.pathLabel = new System.Windows.Forms.Label();
            this.backupLocation = new System.Windows.Forms.TextBox();
            this.fileSelection = new System.Windows.Forms.TabPage();
            this.standardXMLSelection = new System.Windows.Forms.Button();
            this.allLogic = new System.Windows.Forms.Button();
            this.noLogic = new System.Windows.Forms.Button();
            this.allZenon = new System.Windows.Forms.Button();
            this.noZenon = new System.Windows.Forms.Button();
            this.advZenonLabel = new System.Windows.Forms.Label();
            this.advLogicLabels = new System.Windows.Forms.Label();
            this.logicXMLlist = new System.Windows.Forms.CheckedListBox();
            this.zenonXMLlist = new System.Windows.Forms.CheckedListBox();
            this.settings = new System.Windows.Forms.TabPage();
            this.deleteCheckList = new System.Windows.Forms.CheckedListBox();
            this.deleteListLabel = new System.Windows.Forms.Label();
            this.defaultDirectory = new System.Windows.Forms.TextBox();
            this.defaultDirectoryLabel = new System.Windows.Forms.Label();
            this.settingsPanel1 = new System.Windows.Forms.Panel();
            this.deleteExistingFiles = new System.Windows.Forms.RadioButton();
            this.replaceExistingFiles = new System.Windows.Forms.RadioButton();
            this.settingsLabel1 = new System.Windows.Forms.Label();
            this.fileBrowserButton = new System.Windows.Forms.Button();
            this.exit = new System.Windows.Forms.Button();
            this.backupConfirm = new System.Windows.Forms.Button();
            this.fileOverwrite = new System.Windows.Forms.CheckBox();
            this.tabControl.SuspendLayout();
            this.mainTab.SuspendLayout();
            this.optionalCheckBoxes.SuspendLayout();
            this.fileSelection.SuspendLayout();
            this.settings.SuspendLayout();
            this.settingsPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.AccessibleName = "tab control";
            this.tabControl.Controls.Add(this.mainTab);
            this.tabControl.Controls.Add(this.fileSelection);
            this.tabControl.Controls.Add(this.settings);
            this.tabControl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(357, 213);
            this.tabControl.TabIndex = 0;
            // 
            // mainTab
            // 
            this.mainTab.AccessibleName = "main tab";
            this.mainTab.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.mainTab.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.mainTab.Controls.Add(this.checkBoxLabel);
            this.mainTab.Controls.Add(this.optionalCheckBoxes);
            this.mainTab.Controls.Add(this.repoLabel);
            this.mainTab.Controls.Add(this.repoLocation);
            this.mainTab.Controls.Add(this.backupLabel);
            this.mainTab.Controls.Add(this.backupName);
            this.mainTab.Controls.Add(this.pathLabel);
            this.mainTab.Controls.Add(this.backupLocation);
            this.mainTab.Location = new System.Drawing.Point(4, 22);
            this.mainTab.Name = "mainTab";
            this.mainTab.Padding = new System.Windows.Forms.Padding(3);
            this.mainTab.Size = new System.Drawing.Size(349, 187);
            this.mainTab.TabIndex = 0;
            this.mainTab.Text = "Main Tab";
            // 
            // checkBoxLabel
            // 
            this.checkBoxLabel.AccessibleName = "optional backup files";
            this.checkBoxLabel.AutoSize = true;
            this.checkBoxLabel.Location = new System.Drawing.Point(12, 141);
            this.checkBoxLabel.Name = "checkBoxLabel";
            this.checkBoxLabel.Size = new System.Drawing.Size(110, 13);
            this.checkBoxLabel.TabIndex = 26;
            this.checkBoxLabel.Text = "Optional Backup Files";
            // 
            // optionalCheckBoxes
            // 
            this.optionalCheckBoxes.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.optionalCheckBoxes.BackColor = System.Drawing.SystemColors.Window;
            this.optionalCheckBoxes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.optionalCheckBoxes.Controls.Add(this.coCheckBox);
            this.optionalCheckBoxes.Controls.Add(this.gpCheckBox);
            this.optionalCheckBoxes.Controls.Add(this.cmCheckBox);
            this.optionalCheckBoxes.Location = new System.Drawing.Point(9, 155);
            this.optionalCheckBoxes.Name = "optionalCheckBoxes";
            this.optionalCheckBoxes.Size = new System.Drawing.Size(329, 21);
            this.optionalCheckBoxes.TabIndex = 24;
            // 
            // coCheckBox
            // 
            this.coCheckBox.AccessibleName = "changeover checkbox";
            this.coCheckBox.AutoSize = true;
            this.coCheckBox.Location = new System.Drawing.Point(245, 2);
            this.coCheckBox.Name = "coCheckBox";
            this.coCheckBox.Size = new System.Drawing.Size(84, 17);
            this.coCheckBox.TabIndex = 14;
            this.coCheckBox.Text = "Changeover";
            this.coCheckBox.UseVisualStyleBackColor = true;
            // 
            // gpCheckBox
            // 
            this.gpCheckBox.AccessibleName = "guided procedures checkbox";
            this.gpCheckBox.AutoSize = true;
            this.gpCheckBox.Location = new System.Drawing.Point(119, 2);
            this.gpCheckBox.Name = "gpCheckBox";
            this.gpCheckBox.Size = new System.Drawing.Size(114, 17);
            this.gpCheckBox.TabIndex = 13;
            this.gpCheckBox.Text = "GuidedProcedures";
            this.gpCheckBox.UseVisualStyleBackColor = true;
            // 
            // cmCheckBox
            // 
            this.cmCheckBox.AccessibleName = "cartoner manuals checkbox";
            this.cmCheckBox.AutoSize = true;
            this.cmCheckBox.Location = new System.Drawing.Point(1, 2);
            this.cmCheckBox.Name = "cmCheckBox";
            this.cmCheckBox.Size = new System.Drawing.Size(106, 17);
            this.cmCheckBox.TabIndex = 12;
            this.cmCheckBox.Text = "CartonerManuals";
            this.cmCheckBox.UseVisualStyleBackColor = true;
            // 
            // repoLabel
            // 
            this.repoLabel.AccessibleName = "repository location";
            this.repoLabel.AutoSize = true;
            this.repoLabel.Location = new System.Drawing.Point(12, 96);
            this.repoLabel.Name = "repoLabel";
            this.repoLabel.Size = new System.Drawing.Size(101, 13);
            this.repoLabel.TabIndex = 23;
            this.repoLabel.Text = "Repository Location";
            // 
            // repoLocation
            // 
            this.repoLocation.AccessibleName = "repository location text box";
            this.repoLocation.Location = new System.Drawing.Point(10, 112);
            this.repoLocation.Name = "repoLocation";
            this.repoLocation.Size = new System.Drawing.Size(329, 20);
            this.repoLocation.TabIndex = 22;
            // 
            // backupLabel
            // 
            this.backupLabel.AccessibleName = "zenon backup file name";
            this.backupLabel.AutoSize = true;
            this.backupLabel.Location = new System.Drawing.Point(12, 51);
            this.backupLabel.Name = "backupLabel";
            this.backupLabel.Size = new System.Drawing.Size(128, 13);
            this.backupLabel.TabIndex = 21;
            this.backupLabel.Text = "Zenon Backup File Name";
            // 
            // backupName
            // 
            this.backupName.AccessibleName = "zenon backup file name textbox";
            this.backupName.Location = new System.Drawing.Point(9, 67);
            this.backupName.Name = "backupName";
            this.backupName.Size = new System.Drawing.Size(331, 20);
            this.backupName.TabIndex = 20;
            // 
            // pathLabel
            // 
            this.pathLabel.AccessibleName = "zenon backup file location";
            this.pathLabel.AutoSize = true;
            this.pathLabel.Location = new System.Drawing.Point(12, 6);
            this.pathLabel.Name = "pathLabel";
            this.pathLabel.Size = new System.Drawing.Size(141, 13);
            this.pathLabel.TabIndex = 17;
            this.pathLabel.Text = "Zenon Backup File Location";
            // 
            // backupLocation
            // 
            this.backupLocation.AccessibleName = "zenon backup file location text box";
            this.backupLocation.Location = new System.Drawing.Point(9, 22);
            this.backupLocation.Name = "backupLocation";
            this.backupLocation.Size = new System.Drawing.Size(331, 20);
            this.backupLocation.TabIndex = 15;
            // 
            // fileSelection
            // 
            this.fileSelection.AccessibleName = "advanced settings";
            this.fileSelection.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.fileSelection.Controls.Add(this.standardXMLSelection);
            this.fileSelection.Controls.Add(this.allLogic);
            this.fileSelection.Controls.Add(this.noLogic);
            this.fileSelection.Controls.Add(this.allZenon);
            this.fileSelection.Controls.Add(this.noZenon);
            this.fileSelection.Controls.Add(this.advZenonLabel);
            this.fileSelection.Controls.Add(this.advLogicLabels);
            this.fileSelection.Controls.Add(this.logicXMLlist);
            this.fileSelection.Controls.Add(this.zenonXMLlist);
            this.fileSelection.Location = new System.Drawing.Point(4, 22);
            this.fileSelection.Name = "fileSelection";
            this.fileSelection.Padding = new System.Windows.Forms.Padding(3);
            this.fileSelection.Size = new System.Drawing.Size(349, 187);
            this.fileSelection.TabIndex = 1;
            this.fileSelection.Text = "File Selection";
            // 
            // standardXMLSelection
            // 
            this.standardXMLSelection.AccessibleName = "standard xml selection";
            this.standardXMLSelection.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.standardXMLSelection.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.standardXMLSelection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.standardXMLSelection.Location = new System.Drawing.Point(143, 158);
            this.standardXMLSelection.Name = "standardXMLSelection";
            this.standardXMLSelection.Size = new System.Drawing.Size(60, 23);
            this.standardXMLSelection.TabIndex = 27;
            this.standardXMLSelection.Text = "Standard";
            this.standardXMLSelection.UseVisualStyleBackColor = false;
            this.standardXMLSelection.Click += new System.EventHandler(this.standardXMLSelection_Click);
            // 
            // allLogic
            // 
            this.allLogic.AccessibleName = "check all logic xmls";
            this.allLogic.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.allLogic.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.allLogic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.allLogic.Location = new System.Drawing.Point(288, 158);
            this.allLogic.Name = "allLogic";
            this.allLogic.Size = new System.Drawing.Size(50, 23);
            this.allLogic.TabIndex = 26;
            this.allLogic.Text = "All";
            this.allLogic.UseVisualStyleBackColor = false;
            this.allLogic.Click += new System.EventHandler(this.allLogic_Click);
            // 
            // noLogic
            // 
            this.noLogic.AccessibleName = "uncheck all logic xmls";
            this.noLogic.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.noLogic.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.noLogic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.noLogic.Location = new System.Drawing.Point(232, 158);
            this.noLogic.Name = "noLogic";
            this.noLogic.Size = new System.Drawing.Size(50, 23);
            this.noLogic.TabIndex = 25;
            this.noLogic.Text = "None";
            this.noLogic.UseVisualStyleBackColor = false;
            this.noLogic.Click += new System.EventHandler(this.noLogic_Click);
            // 
            // allZenon
            // 
            this.allZenon.AccessibleName = "check all zenon xmls";
            this.allZenon.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.allZenon.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.allZenon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.allZenon.Location = new System.Drawing.Point(64, 158);
            this.allZenon.Name = "allZenon";
            this.allZenon.Size = new System.Drawing.Size(50, 23);
            this.allZenon.TabIndex = 24;
            this.allZenon.Text = "All";
            this.allZenon.UseVisualStyleBackColor = false;
            this.allZenon.Click += new System.EventHandler(this.allZenon_Click);
            // 
            // noZenon
            // 
            this.noZenon.AccessibleName = "uncheck all zenon xmls";
            this.noZenon.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.noZenon.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.noZenon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.noZenon.Location = new System.Drawing.Point(8, 158);
            this.noZenon.Name = "noZenon";
            this.noZenon.Size = new System.Drawing.Size(50, 23);
            this.noZenon.TabIndex = 23;
            this.noZenon.Text = "None";
            this.noZenon.UseVisualStyleBackColor = false;
            this.noZenon.Click += new System.EventHandler(this.noZenon_Click);
            // 
            // advZenonLabel
            // 
            this.advZenonLabel.AccessibleName = "advanced zenon xmls";
            this.advZenonLabel.AutoSize = true;
            this.advZenonLabel.Location = new System.Drawing.Point(12, 7);
            this.advZenonLabel.Name = "advZenonLabel";
            this.advZenonLabel.Size = new System.Drawing.Size(68, 13);
            this.advZenonLabel.TabIndex = 3;
            this.advZenonLabel.Text = "Zenon XMLs";
            // 
            // advLogicLabels
            // 
            this.advLogicLabels.AccessibleName = "advanced logic xmls";
            this.advLogicLabels.AutoSize = true;
            this.advLogicLabels.Location = new System.Drawing.Point(181, 7);
            this.advLogicLabels.Name = "advLogicLabels";
            this.advLogicLabels.Size = new System.Drawing.Size(63, 13);
            this.advLogicLabels.TabIndex = 2;
            this.advLogicLabels.Text = "Logic XMLs";
            // 
            // logicXMLlist
            // 
            this.logicXMLlist.AccessibleName = "logic xml list";
            this.logicXMLlist.CheckOnClick = true;
            this.logicXMLlist.FormattingEnabled = true;
            this.logicXMLlist.HorizontalScrollbar = true;
            this.logicXMLlist.Location = new System.Drawing.Point(178, 24);
            this.logicXMLlist.Name = "logicXMLlist";
            this.logicXMLlist.ScrollAlwaysVisible = true;
            this.logicXMLlist.Size = new System.Drawing.Size(160, 124);
            this.logicXMLlist.TabIndex = 1;
            // 
            // zenonXMLlist
            // 
            this.zenonXMLlist.AccessibleName = "zenon xml list";
            this.zenonXMLlist.CheckOnClick = true;
            this.zenonXMLlist.FormattingEnabled = true;
            this.zenonXMLlist.HorizontalScrollbar = true;
            this.zenonXMLlist.Location = new System.Drawing.Point(8, 24);
            this.zenonXMLlist.Name = "zenonXMLlist";
            this.zenonXMLlist.ScrollAlwaysVisible = true;
            this.zenonXMLlist.Size = new System.Drawing.Size(160, 124);
            this.zenonXMLlist.TabIndex = 0;
            // 
            // settings
            // 
            this.settings.AccessibleName = "settings";
            this.settings.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.settings.Controls.Add(this.fileOverwrite);
            this.settings.Controls.Add(this.deleteCheckList);
            this.settings.Controls.Add(this.deleteListLabel);
            this.settings.Controls.Add(this.defaultDirectory);
            this.settings.Controls.Add(this.defaultDirectoryLabel);
            this.settings.Controls.Add(this.settingsPanel1);
            this.settings.Controls.Add(this.settingsLabel1);
            this.settings.Location = new System.Drawing.Point(4, 22);
            this.settings.Name = "settings";
            this.settings.Padding = new System.Windows.Forms.Padding(3);
            this.settings.Size = new System.Drawing.Size(349, 187);
            this.settings.TabIndex = 2;
            this.settings.Text = "Settings";
            // 
            // deleteCheckList
            // 
            this.deleteCheckList.AccessibleName = "directory selector";
            this.deleteCheckList.CheckOnClick = true;
            this.deleteCheckList.ColumnWidth = 145;
            this.deleteCheckList.Enabled = false;
            this.deleteCheckList.FormattingEnabled = true;
            this.deleteCheckList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.deleteCheckList.Items.AddRange(new object[] {
            "CartonerManuals",
            "GuidedProcedures",
            "Changeover",
            "ZenonXMLs",
            "Logic"});
            this.deleteCheckList.Location = new System.Drawing.Point(9, 65);
            this.deleteCheckList.MultiColumn = true;
            this.deleteCheckList.Name = "deleteCheckList";
            this.deleteCheckList.Size = new System.Drawing.Size(300, 49);
            this.deleteCheckList.TabIndex = 30;
            // 
            // deleteListLabel
            // 
            this.deleteListLabel.AccessibleName = "which directories should be deleted";
            this.deleteListLabel.AutoSize = true;
            this.deleteListLabel.Location = new System.Drawing.Point(12, 49);
            this.deleteListLabel.Name = "deleteListLabel";
            this.deleteListLabel.Size = new System.Drawing.Size(182, 13);
            this.deleteListLabel.TabIndex = 29;
            this.deleteListLabel.Text = "Which directories should be deleted?";
            // 
            // defaultDirectory
            // 
            this.defaultDirectory.AccessibleName = "defaultDirectory";
            this.defaultDirectory.Location = new System.Drawing.Point(9, 136);
            this.defaultDirectory.Name = "defaultDirectory";
            this.defaultDirectory.Size = new System.Drawing.Size(300, 20);
            this.defaultDirectory.TabIndex = 27;
            this.defaultDirectory.Text = "C:\\";
            // 
            // defaultDirectoryLabel
            // 
            this.defaultDirectoryLabel.AccessibleName = "default file browser directory";
            this.defaultDirectoryLabel.AutoSize = true;
            this.defaultDirectoryLabel.Location = new System.Drawing.Point(12, 120);
            this.defaultDirectoryLabel.Name = "defaultDirectoryLabel";
            this.defaultDirectoryLabel.Size = new System.Drawing.Size(146, 13);
            this.defaultDirectoryLabel.TabIndex = 26;
            this.defaultDirectoryLabel.Text = "Default File Browser Directory";
            // 
            // settingsPanel1
            // 
            this.settingsPanel1.AccessibleName = "deletion selection";
            this.settingsPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.settingsPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.settingsPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.settingsPanel1.Controls.Add(this.deleteExistingFiles);
            this.settingsPanel1.Controls.Add(this.replaceExistingFiles);
            this.settingsPanel1.Location = new System.Drawing.Point(9, 22);
            this.settingsPanel1.Name = "settingsPanel1";
            this.settingsPanel1.Size = new System.Drawing.Size(300, 21);
            this.settingsPanel1.TabIndex = 25;
            // 
            // deleteExistingFiles
            // 
            this.deleteExistingFiles.AccessibleName = "delete existing directories";
            this.deleteExistingFiles.AutoSize = true;
            this.deleteExistingFiles.Location = new System.Drawing.Point(144, 1);
            this.deleteExistingFiles.Name = "deleteExistingFiles";
            this.deleteExistingFiles.Size = new System.Drawing.Size(148, 17);
            this.deleteExistingFiles.TabIndex = 7;
            this.deleteExistingFiles.Text = "Delete Existing Directories";
            this.deleteExistingFiles.UseVisualStyleBackColor = true;
            this.deleteExistingFiles.CheckedChanged += new System.EventHandler(this.deleteExistingFiles_CheckedChanged);
            // 
            // replaceExistingFiles
            // 
            this.replaceExistingFiles.AccessibleName = "replace existing files";
            this.replaceExistingFiles.AutoSize = true;
            this.replaceExistingFiles.Checked = true;
            this.replaceExistingFiles.Location = new System.Drawing.Point(3, 1);
            this.replaceExistingFiles.Name = "replaceExistingFiles";
            this.replaceExistingFiles.Size = new System.Drawing.Size(128, 17);
            this.replaceExistingFiles.TabIndex = 8;
            this.replaceExistingFiles.TabStop = true;
            this.replaceExistingFiles.Text = "Replace Existing Files";
            this.replaceExistingFiles.UseVisualStyleBackColor = true;
            this.replaceExistingFiles.CheckedChanged += new System.EventHandler(this.replaceExistingFiles_CheckedChanged);
            // 
            // settingsLabel1
            // 
            this.settingsLabel1.AccessibleName = "what should the program do when transferring files";
            this.settingsLabel1.AutoSize = true;
            this.settingsLabel1.Location = new System.Drawing.Point(12, 6);
            this.settingsLabel1.Name = "settingsLabel1";
            this.settingsLabel1.Size = new System.Drawing.Size(252, 13);
            this.settingsLabel1.TabIndex = 1;
            this.settingsLabel1.Text = "What should the program do when transferring files?";
            // 
            // fileBrowserButton
            // 
            this.fileBrowserButton.AccessibleName = "open file browser";
            this.fileBrowserButton.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.fileBrowserButton.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.fileBrowserButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fileBrowserButton.Location = new System.Drawing.Point(93, 226);
            this.fileBrowserButton.Name = "fileBrowserButton";
            this.fileBrowserButton.Size = new System.Drawing.Size(120, 23);
            this.fileBrowserButton.TabIndex = 22;
            this.fileBrowserButton.Text = "Open File Browser";
            this.fileBrowserButton.UseVisualStyleBackColor = false;
            this.fileBrowserButton.Click += new System.EventHandler(this.fileBrowserButton_Click);
            // 
            // exit
            // 
            this.exit.AccessibleName = "exit button";
            this.exit.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.exit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exit.Location = new System.Drawing.Point(12, 226);
            this.exit.Name = "exit";
            this.exit.Size = new System.Drawing.Size(50, 23);
            this.exit.TabIndex = 21;
            this.exit.Text = "Exit";
            this.exit.UseVisualStyleBackColor = false;
            this.exit.Click += new System.EventHandler(this.exit_Click);
            // 
            // backupConfirm
            // 
            this.backupConfirm.AccessibleName = "extract zip";
            this.backupConfirm.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.backupConfirm.Cursor = System.Windows.Forms.Cursors.Default;
            this.backupConfirm.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.backupConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backupConfirm.Location = new System.Drawing.Point(244, 226);
            this.backupConfirm.Name = "backupConfirm";
            this.backupConfirm.Size = new System.Drawing.Size(100, 23);
            this.backupConfirm.TabIndex = 20;
            this.backupConfirm.Text = "Extract ZIP";
            this.backupConfirm.UseVisualStyleBackColor = false;
            this.backupConfirm.Click += new System.EventHandler(this.backupToolStep1);
            // 
            // fileOverwrite
            // 
            this.fileOverwrite.AccessibleName = "overwrite existing files when moving?";
            this.fileOverwrite.AutoSize = true;
            this.fileOverwrite.Location = new System.Drawing.Point(12, 164);
            this.fileOverwrite.Name = "fileOverwrite";
            this.fileOverwrite.Size = new System.Drawing.Size(220, 17);
            this.fileOverwrite.TabIndex = 31;
            this.fileOverwrite.Text = "Overwrite existing files when transferring?";
            this.fileOverwrite.UseVisualStyleBackColor = true;
            // 
            // BackupTool
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.ClientSize = new System.Drawing.Size(357, 261);
            this.ControlBox = false;
            this.Controls.Add(this.fileBrowserButton);
            this.Controls.Add(this.exit);
            this.Controls.Add(this.backupConfirm);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.MaximumSize = new System.Drawing.Size(373, 300);
            this.Name = "BackupTool";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zenon Backup Tool";
            this.Load += new System.EventHandler(this.BackupTool_Load);
            this.tabControl.ResumeLayout(false);
            this.mainTab.ResumeLayout(false);
            this.mainTab.PerformLayout();
            this.optionalCheckBoxes.ResumeLayout(false);
            this.optionalCheckBoxes.PerformLayout();
            this.fileSelection.ResumeLayout(false);
            this.fileSelection.PerformLayout();
            this.settings.ResumeLayout(false);
            this.settings.PerformLayout();
            this.settingsPanel1.ResumeLayout(false);
            this.settingsPanel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage mainTab;
        private System.Windows.Forms.Label repoLabel;
        private System.Windows.Forms.TextBox repoLocation;
        private System.Windows.Forms.TextBox backupName;
        private System.Windows.Forms.TextBox backupLocation;
        private System.Windows.Forms.TabPage fileSelection;
        private System.Windows.Forms.CheckedListBox logicXMLlist;
        private System.Windows.Forms.CheckedListBox zenonXMLlist;
        private System.Windows.Forms.Label advZenonLabel;
        private System.Windows.Forms.Label advLogicLabels;
        private System.Windows.Forms.Button fileBrowserButton;
        private System.Windows.Forms.Button exit;
        private System.Windows.Forms.Button backupConfirm;
        private System.Windows.Forms.Button allZenon;
        private System.Windows.Forms.Button noZenon;
        private System.Windows.Forms.Button allLogic;
        private System.Windows.Forms.Button noLogic;
        private System.Windows.Forms.Button standardXMLSelection;
        private System.Windows.Forms.TabPage settings;
        private System.Windows.Forms.Label settingsLabel1;
        private System.Windows.Forms.RadioButton replaceExistingFiles;
        private System.Windows.Forms.RadioButton deleteExistingFiles;
        private System.Windows.Forms.Label checkBoxLabel;
        private System.Windows.Forms.Label backupLabel;
        private System.Windows.Forms.Label pathLabel;
        private System.Windows.Forms.Panel optionalCheckBoxes;
        private System.Windows.Forms.CheckBox coCheckBox;
        private System.Windows.Forms.CheckBox gpCheckBox;
        private System.Windows.Forms.CheckBox cmCheckBox;
        private System.Windows.Forms.Panel settingsPanel1;
        private System.Windows.Forms.Label defaultDirectoryLabel;
        private System.Windows.Forms.TextBox defaultDirectory;
        private System.Windows.Forms.Label deleteListLabel;
        private System.Windows.Forms.CheckedListBox deleteCheckList;
        private System.Windows.Forms.CheckBox fileOverwrite;
    }
}

