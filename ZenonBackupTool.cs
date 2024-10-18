using System;
using System.IO;
using System.Xml;
using System.Windows.Forms;
using System.IO.Compression;
using System.Collections.Generic;
using Microsoft.WindowsAPICodePack.Dialogs;


namespace BackupExtractor
{
    public partial class BackupTool : Form
    {
        #region Variable Declaration

        // global variables
        OpenFileDialog fileBrowser = new OpenFileDialog();
        CommonOpenFileDialog openFileDialog = new CommonOpenFileDialog();

        // saved file paths
        string textFile = Path.Combine(Directory.GetCurrentDirectory(), "saves.txt");

        // misc variables
        DialogResult result;
        bool error = false;
        bool deleteDirectory = false;
        bool replaceFiles = false;

        // global path variables
        string defaultDirectoryPath;
        string zipPath;
        string zipName;
        string gitPath;
        string zipPathFullName;
        string extractFolder;
        string movableFiles;
        string movingLogic;
        string movingZenon;

        #endregion

        #region Initialization

        public BackupTool()
        {
            InitializeComponent();
        }
        private void BackupTool_Load(object sender, EventArgs e)
        {
            if (File.Exists(textFile))
            {
                using (StreamReader sr = File.OpenText(textFile))
                {
                    // --------------------------------------------------- MAIN TAB PATHS
                    Console.WriteLine(sr.ReadLine() + " MAIN TAB PATHS LOADED");
                    zipPath = sr.ReadLine().Substring(11);
                    zipName = sr.ReadLine().Substring(11);
                    gitPath = sr.ReadLine().Substring(11);

                    // put file path into text box
                    backupLocation.Text = zipPath;
                    backupName.Text = zipName;
                    repoLocation.Text = gitPath;
                    defaultDirectory.Text = defaultDirectoryPath;

                    if ((zipPath != null || zipPath.Length > 0) && (zipName != null || zipPath.Length > 0))
                    {
                        zipPathFullName = Path.Combine(zipPath, zipName);    // fill backup path including filename
                        extractFolder = Path.Combine(zipPath, "BackupToolTempFolder");  // folder to extract backup to
                        movableFiles = Path.Combine(extractFolder, "MovableFiles");  // movable files temporary directory
                        movingLogic = Path.Combine(movableFiles, "Logic");   // combine to get logic folder
                        movingZenon = Path.Combine(movableFiles, "ZenonXMLs");     // combine to get zenonXMLs folder
                    }

                    // ------------------------------ MAIN TAB OPT FILES ------------------------------
                    Console.WriteLine(sr.ReadLine() + " MAIN TAB OPT FILE SELECTIONS LOADED");
                    string cm = sr.ReadLine();
                    string gp = sr.ReadLine();
                    string co = sr.ReadLine();
                    if (cm.Contains("True")) cmCheckBox.Checked = true;
                    if (gp.Contains("True")) gpCheckBox.Checked = true;
                    if (co.Contains("True")) coCheckBox.Checked = true;

                    // --------------------------------------------- SETTINGS TAB ---------------------------------------------
                    Console.WriteLine(sr.ReadLine() + " SETTINGS TAB LOADED");
                    defaultDirectoryPath = sr.ReadLine().Substring(20);
                    if (defaultDirectoryPath == null || defaultDirectoryPath.Length == 0) defaultDirectoryPath = "C:\\";
                    defaultDirectory.Text = defaultDirectoryPath;

                    string dd = sr.ReadLine();
                    if (dd.Contains("True"))
                    {
                        deleteDirectory = true;
                        deleteExistingFiles.Checked = true;
                        replaceExistingFiles.Checked = false;
                    }

                    string rf = sr.ReadLine();
                    if (rf.Contains("True"))
                    {
                        replaceFiles = true;
                        deleteExistingFiles.Checked = false;
                        replaceExistingFiles.Checked = true;
                    }

                    string fo = sr.ReadLine();
                    if (fo.Contains("True")) fileOverwrite.Checked = true;

                    // ------------------------- DELETE CHECKLIST -------------------------
                    Console.WriteLine(sr.ReadLine() + " DELETE CHECKLIST LOADED");
                    string line;
                    while (true)
                    {
                        line = sr.ReadLine();
                        if (line.Contains("ZENON")) break;
                        string[] parts = line.Split(',');
                        int temp = deleteCheckList.Items.IndexOf(parts[0]);
                        deleteCheckList.SetItemChecked(temp, bool.Parse(parts[1]));
                    }

                    // ------------------------- ZENON CHECKLIST -------------------------
                    Console.WriteLine(line + " ZENON CHECKLIST LOADED");
                    while (true)
                    {
                        line = sr.ReadLine();
                        if (line.Contains("LOGIC")) break;
                        string[] parts = line.Split(',');
                        zenonXMLlist.Items.Add(parts[0], bool.Parse(parts[1]));
                    }

                    // ------------------------- LOGIC CHECKLIST -------------------------
                    Console.WriteLine(line + " LOGIC CHECKLIST LOADED");
                    while (true)
                    {
                        line = sr.ReadLine();
                        if (line == null) break;
                        string[] parts = line.Split(',');
                        logicXMLlist.Items.Add(parts[0], bool.Parse(parts[1]));
                    }
                }
            }
        }

        #endregion

        #region Sub-Programs

        private static void deleteFiles(string dir, List<string> fileList)
        {
            foreach (string file in fileList)
            {
                if (File.Exists(Path.Combine(dir, (file + ".xml"))))
                {
                    File.Delete(Path.Combine(dir, (file + ".xml")));
                    Console.WriteLine("Deleted: " + file);
                }
            }
        }
        private static void moveDirectories(string source, string destination, bool overwrite = false, bool dirCheck = false)
        {
            // Check if the destination directory exists, if not, create it.
            if (!Directory.Exists(destination) && dirCheck == true)
            {
                Directory.CreateDirectory(destination);
            }

            // Get the files in the directory and copy them to the new location.
            FileInfo[] files = new DirectoryInfo(source).GetFiles();
            foreach (FileInfo file in files)
            {
                string newPath = Path.Combine(destination, file.Name);
                file.CopyTo(newPath, true);
            }

            // Get the subdirectories for the specified directory.
            DirectoryInfo[] dirs = new DirectoryInfo(source).GetDirectories();

            foreach (DirectoryInfo subdir in dirs)
            {
                string tempPath = Path.Combine(destination, subdir.Name);
                moveDirectories(subdir.FullName, tempPath, overwrite, true);
            }
        }
        private static void extractZip(string zip, string extract)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zip))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string destinationPath = Path.GetFullPath(Path.Combine(extract, entry.FullName));

                    // Ensures that the destination folder exists
                    Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));

                    // Extracts the entry and overwrites if it already exists
                    entry.ExtractToFile(destinationPath, overwrite: true);
                }
            }
        }
        private static void populateLists(string path, CheckedListBox list)
        {
            string[] files = Directory.GetFiles(path);  // get files in current directory

            // convert checkedlistbox to hashset to prevent duplicates
            HashSet<string> currentList = new HashSet<string>();
            List<string> checkedItems = new List<string>();
            foreach (object item in list.Items)
            {
                string str = Path.GetFileNameWithoutExtension(item.ToString());
                currentList.Add(str);
                if (list.CheckedItems.Contains(str))
                {
                    checkedItems.Add(str);
                }
            }

            // remove items in list that don't exist in directory (path)
            foreach (string item in currentList)
            {
                if (!File.Exists(item))
                {
                    list.Items.Remove(item);
                }
            }

            // add new items from directory (path)
            foreach (string item in files)
            {
                string str = Path.GetFileNameWithoutExtension(item.ToString());
                if (!currentList.Contains(item))
                {
                    list.Items.Add(str);
                    if (checkedItems.Contains(str))
                    {
                        list.SetItemChecked(list.Items.IndexOf(str), true);
                    }
                }
            }
        }
        private static List<string> getUnCheckedItems(CheckedListBox list)
        {
            List<string> unCheckedItems = new List<string>();
            foreach (object item in list.Items)
            {
                string str = Path.GetFileNameWithoutExtension(item.ToString());
                if (!list.CheckedItems.Contains(str))
                {
                    unCheckedItems.Add(str);
                    Console.WriteLine("UnChecked: " + str);
                }
            }
            return unCheckedItems;
        }

        #endregion

        #region Persistant Buttons

        private void exit_Click(object sender, EventArgs e)
        {
            this.Enabled = false;

            if (Directory.Exists(extractFolder)) Directory.Delete(extractFolder, true); // check if temp folder exists

            using (TextWriter tw = new StreamWriter(textFile))
            {   // formatting is such that the file can be edited outside of the program if desired
                tw.WriteLine($"-------- MAIN TAB PATHS --------");
                tw.WriteLine($"ZIP PATH | {zipPath}");
                tw.WriteLine($"ZIP NAME | {zipName}");
                tw.WriteLine($"GIT PATH | {gitPath}");

                tw.WriteLine($"------ MAIN TAB OPT FILES ------");
                tw.WriteLine($"CARTONER MANUALS  | {cmCheckBox.Checked}");
                tw.WriteLine($"GUIDED PROCEDURES | {gpCheckBox.Checked}");
                tw.WriteLine($"CHANGEOVER        | {coCheckBox.Checked}");

                tw.WriteLine($"--------- SETTINGS TAB ---------");
                tw.WriteLine($"DEFAULT DIRECTORY | {defaultDirectoryPath}");
                tw.WriteLine($"DELETE EXISTING   | {deleteExistingFiles.Checked}");
                tw.WriteLine($"REPLACE EXISTING  | {replaceExistingFiles.Checked}");
                tw.WriteLine($"FILE OVERWRITE    | {fileOverwrite.Checked}");

                tw.WriteLine($"------- DELETE CHECKLIST -------");
                foreach (object item in deleteCheckList.Items)
                {
                    bool isChecked = deleteCheckList.CheckedItems.Contains(item);
                    tw.WriteLine($"{item.ToString()}, {isChecked}");
                }

                tw.WriteLine($"---- SAVED ZENON SELECTIONS ----");
                foreach (object item in zenonXMLlist.Items)
                {
                    bool isChecked = zenonXMLlist.CheckedItems.Contains(item);
                    tw.WriteLine($"{item.ToString()},{isChecked}");
                }

                tw.WriteLine($"---- SAVED LOGIC SELECTIONS ----");
                foreach (object item in logicXMLlist.Items)
                {
                    bool isChecked = logicXMLlist.CheckedItems.Contains(item);
                    tw.WriteLine($"{item.ToString()},{isChecked}");
                }

                tw.Flush(); // flush buffer to text file
                Console.WriteLine("Variables Saved");
            }

            Application.Exit();
        }
        private void fileBrowserButton_Click(object sender, EventArgs e)
        {
            // disable form to prevent spam
            this.Enabled = false;

            if (tabControl.SelectedTab.Name != "settings")
            {
                // Select Zenon Backup File
                fileBrowser.InitialDirectory = defaultDirectoryPath;    // initial directory
                fileBrowser.Title = "Select Backip File";       // window title
                fileBrowser.Filter = "Zenon Backup File | *.zip";       // zip filter
                DialogResult backupFile = fileBrowser.ShowDialog();     // get dialog result
                if (backupFile == DialogResult.OK)
                {
                    zipPath = fileBrowser.FileName;     // get filename from browser
                    var pathArray = zipPath.Split('\\');    // split path by \ character
                    zipName = pathArray[pathArray.Length - 1];       // get zip name from path
                    int zipLength = zipPath.Length - zipName.Length - 1;    // get path minus zip name
                    zipPath = zipPath.Substring(0, zipLength);      // cut filename off path                
                    backupLocation.Text = zipPath;      // put file path into text box
                    backupName.Text = zipName;      // put file name into text box
                }

                // Select Repository
                openFileDialog.Title = "Select Repository Location";    // window title
                openFileDialog.IsFolderPicker = true;
                openFileDialog.InitialDirectory = defaultDirectoryPath;
                CommonFileDialogResult gitRepo = openFileDialog.ShowDialog();     // get dialog result
                if (gitRepo == CommonFileDialogResult.Ok)
                {
                    gitPath = openFileDialog.FileName;     // get filename from browser              
                    repoLocation.Text = gitPath;        // put file path into text box
                }

                zipPathFullName = Path.Combine(zipPath, zipName);    // fill backup path including filename
                extractFolder = Path.Combine(zipPath, "BackupToolTempFolder");  // folder to extract backup to
                movableFiles = Path.Combine(extractFolder, "MovableFiles");  // movable files temporary directory
                movingLogic = Path.Combine(movableFiles, "Logic");   // combine to get logic folder
                movingZenon = Path.Combine(movableFiles, "ZenonXMLs");     // combine to get zenonXMLs folder
            }
            else if (tabControl.SelectedTab.Name == "settings")
            {
                // Select default file dialog location
                openFileDialog.Title = "Select Default File Location";    // window title
                openFileDialog.IsFolderPicker = true;
                openFileDialog.InitialDirectory = "C:\\";
                CommonFileDialogResult directorySelection = openFileDialog.ShowDialog();     // get dialog result
                if (directorySelection == CommonFileDialogResult.Ok)
                {
                    defaultDirectoryPath = openFileDialog.FileName; // get filename from browser              
                    defaultDirectory.Text = defaultDirectoryPath;   // put file path into text box
                }
            }

            // enabled form input
            this.Enabled = true;
        }

        #endregion

        #region File Selection Buttons

        private void noZenon_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < zenonXMLlist.Items.Count; i++)
            {
                zenonXMLlist.SetItemChecked(i, false);
            }
        }
        private void allZenon_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < zenonXMLlist.Items.Count; i++)
            {
                zenonXMLlist.SetItemChecked(i, true);
            }
        }
        private void noLogic_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < logicXMLlist.Items.Count; i++)
            {
                logicXMLlist.SetItemChecked(i, false);
            }
        }
        private void allLogic_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < logicXMLlist.Items.Count; i++)
            {
                logicXMLlist.SetItemChecked(i, true);
            }
        }
        private void standardXMLSelection_Click(object sender, EventArgs e)
        {
            // Zenon XML List
            allZenon_Click(sender, e);
            if (zenonXMLlist.Items.Contains("batchunits")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("batchunits"), false); }
            if (zenonXMLlist.Items.Contains("energymanagementsystem")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("energymanagementsystem"), false); }
            if (zenonXMLlist.Items.Contains("menus")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("menus"), false); }
            if (zenonXMLlist.Items.Contains("recipes")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("recipes"), false); }
            if (zenonXMLlist.Items.Contains("sapinterface")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("sapinterface"), false); }
            if (zenonXMLlist.Items.Contains("styles")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("styles"), false); }
            if (zenonXMLlist.Items.Contains("timecontrol")) { zenonXMLlist.SetItemChecked(zenonXMLlist.Items.IndexOf("timecontrol"), false); }

            // Logic XML List
            allLogic_Click(sender, e);
            if (logicXMLlist.Items.Contains("AOI_Event")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("AOI_Event"), false); }
            if (logicXMLlist.Items.Contains("AOI_PackML")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("AOI_PackML"), false); }
            if (logicXMLlist.Items.Contains("AOI_RFID_ReaderHead")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("AOI_RFID_ReaderHead"), false); }
            if (logicXMLlist.Items.Contains("CO_Requirements")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("CO_Requirements"), false); }
            if (logicXMLlist.Items.Contains("GP_Requirements")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("GP_Requirements"), false); }
            if (logicXMLlist.Items.Contains("RangeSlider")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("RangeSlider"), false); }
            if (logicXMLlist.Items.Contains("SIZE")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("SIZE"), false); }
            if (logicXMLlist.Items.Contains("Size_Transfer")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("Size_Transfer"), false); }
            if (logicXMLlist.Items.Contains("STRING_Event")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("STRING_Event"), false); }
            if (logicXMLlist.Items.Contains("UDT_Event")) { logicXMLlist.SetItemChecked(logicXMLlist.Items.IndexOf("UDT_Event"), false); }
        }

        #endregion

        #region Settings Page

        private void replaceExistingFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (sender.ToString().Contains("True"))
            {
                Console.WriteLine("Replace Button Clicked!");

                replaceFiles = replaceExistingFiles.Checked;
                deleteDirectory = deleteExistingFiles.Checked;
                deleteCheckList.Enabled = false;
            }
        }
        private void deleteExistingFiles_CheckedChanged(object sender, EventArgs e)
        {
            if (sender.ToString().Contains("True"))
            {
                Console.WriteLine("Delete Button Clicked!");

                replaceFiles = replaceExistingFiles.Checked;
                deleteDirectory = deleteExistingFiles.Checked;
                deleteCheckList.Enabled = true;
            }
        }

        #endregion

        #region Main Program

        private void backupToolStep1(object sender, EventArgs e)
        {
            this.Enabled = false;   // disable form to prevent spam
            Console.WriteLine("Begin Step 1");

            // list of all directories to be created
            List<string> createdDirectories = new List<string>
            {
                extractFolder,  //  ~/BackupToolTempFolder
                movableFiles,   //  ~/BackupToolTempFolder/MovableFiles
                movingZenon,    //  ~/BackupToolTempFolder/MovableFiles/ZenonXMLs
                movingLogic,    //  ~/BackupToolTempFolder/MovableFiles/Logic

                Path.Combine(movableFiles, "Project_Backups"),      //  ~/BackupToolTempFolder/MovableFiles/Project_Backups
                Path.Combine(movableFiles, "CartonerManuals"),      //  ~/BackupToolTempFolder/MovableFiles/CartonerManuals

                // changeover folder will be created when the subdirectory is created
                Path.Combine(movableFiles, "Changeover", "json"),       //  ~/BackupToolTempFolder/MovableFiles/Changeover/json
                Path.Combine(movableFiles, "Changeover", "Images"),     //  ~/BackupToolTempFolder/MovableFiles/Changeover/json

                // guidedprocedures folder will be created when the subdirectory is created
                Path.Combine(movableFiles, "GuidedProcedures", "json"),     //  ~/BackupToolTempFolder/MovableFiles/GuidedProcedures/Images
                Path.Combine(movableFiles, "GuidedProcedures", "Images")    //  ~/BackupToolTempFolder/MovableFiles/GuidedProcedures/Images
            };

            foreach (string dir in createdDirectories) Directory.CreateDirectory(dir);  // create all directories in createdDirectories list

            // check if zip file path is filled and that zip file exists
            if (zipPath != null && zipPath.Length > 0 && File.Exists(Path.Combine(zipPath, zipName)))
            {
                File.Copy(zipPathFullName, Path.Combine(movableFiles, "Project_Backups", zipName));     // copy project backup to git repo location
                extractZip(zipPathFullName, extractFolder);     // extract project backup to extraction folder

                // make sure git path is valid and the directory exists
                if (gitPath != null && gitPath.Length > 0 && Directory.Exists(gitPath))
                {
                    // make sure version.zip exists
                    if (File.Exists(Path.Combine(extractFolder, "VERSION.ZIP")))
                    {
                        extractZip(Path.Combine(extractFolder, "VERSION.ZIP"), movingZenon);   // extract xml files to movable files folder
                        extractZip(Path.Combine(extractFolder, "BINARY.ZIP"), extractFolder);   // extract binary backup files

                        // get all files with the .src extension in the logic directory
                        var srcFiles = Directory.GetFiles(Path.Combine(extractFolder, "straton", "AUX_HMI"), "*.src");
                        foreach (string currentFile in srcFiles) // for each file in logic files directory
                        {
                            string newFile = Path.GetFileNameWithoutExtension(currentFile);    // current filename without extension
                            newFile = Path.Combine(movingLogic, (newFile + ".xml"));  // add path and xml
                            if (File.Exists(newFile)) File.Delete(newFile);  // if file exists somehow, delete it
                            File.Move(currentFile, Path.Combine(movingLogic, newFile));    // move file to movable files directory and rename to xml
                        }

                        // load check box lists
                        populateLists(movingZenon, zenonXMLlist);
                        populateLists(movingLogic, logicXMLlist);

                        // set up confirm button for step 2
                        backupConfirm.Text = "Transfer Files";
                        backupConfirm.AccessibleName = "transfer files";
                        backupConfirm.Click += backupToolStep2;
                        backupConfirm.Click -= backupToolStep1;
                    }
                    else
                    {
                        // if version.zip does not exist show error
                        MessageBox.Show("VERSION.ZIP not detected in project backup.\n" +
                            "Please make sure your project has XML export enabled.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        error = true;
                    }
                }
                else
                {
                    // if zip path is null or empty error out
                    MessageBox.Show("Make sure your GIT repository path is valid and that the directory exists.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    error = true;
                }
            }
            else
            {
                // if zip path is null or empty error out
                MessageBox.Show("Make sure your ZIP file path is valid and that the ZIP file exists.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                error = true;
            }

            // if extract folder exists, delete it.
            // only runs if an error is encountered.
            if (error == true)
            {
                if (Directory.Exists(extractFolder)) Directory.Delete(extractFolder, true);
                error = false;
                Console.WriteLine("Step 1 Failed");
            }
            else
            {   
                // notify user that the step is complete
                result = MessageBox.Show("Backup Extraction Completed.", "Extraction Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Console.WriteLine("Step 1 Complete");
            }

            this.Enabled = true;    // enable form input
        }
        private void backupToolStep2(object sender, EventArgs e)
        {
            this.Enabled = false;   // disable form input
            Console.WriteLine("Begin Step 2");

            // get unchecked items from lists and put them into delete lists
            List<string> zenonDeleteList = new List<string>(getUnCheckedItems(zenonXMLlist));
            List<string> logicDeleteList = new List<string>(getUnCheckedItems(logicXMLlist));

            // delete files at specified location in specified list
            deleteFiles(movingZenon, zenonDeleteList);
            deleteFiles(movingLogic, logicDeleteList);
            // File.Delete(zipPathFullName);     // delete modified project backup

            // COMMENTED OUT BECAUSE ZENON CAN'T PARSE FORMATTED DOCUMENTS
            // // format and overwrite xml documents
            // string[] filePaths = Directory.GetFiles(movingZenon);
            // foreach(string file in filePaths)
            // {
            //     XmlDocument xml = new XmlDocument();
            //     xml.Load(file);
            //     StringWriter sw = new StringWriter();
            //     XmlTextWriter xtw = new XmlTextWriter(sw);
            //     xtw.Formatting = Formatting.Indented;
            //     xml.WriteTo(xtw);
            //     File.WriteAllText(file, sw.ToString());
            // }

            // if delete directory is checked delete files before moving new files
            if (replaceFiles == false && deleteDirectory == true)
            {
                // cartonermanuals
                if (deleteCheckList.GetItemChecked(0) && Directory.Exists(Path.Combine(gitPath, "CartonerManuals"))) Directory.Delete(Path.Combine(gitPath, "CartonerManuals"), true);

                // guidedprocedures
                if (deleteCheckList.GetItemChecked(1) && Directory.Exists(Path.Combine(gitPath, "GuidedProcedures"))) Directory.Delete(Path.Combine(gitPath, "GuidedProcedures"), true);

                // changeover
                if (deleteCheckList.GetItemChecked(2) && Directory.Exists(Path.Combine(gitPath, "Changeover"))) Directory.Delete(Path.Combine(gitPath, "Changeover"), true);

                // zenonxmls
                if (deleteCheckList.GetItemChecked(3) && Directory.Exists(Path.Combine(gitPath, "ZenonXMLs"))) Directory.Delete(Path.Combine(gitPath, "ZenonXMLs"), true);

                // logic
                if (deleteCheckList.GetItemChecked(4) && Directory.Exists(Path.Combine(gitPath, "Logic"))) Directory.Delete(Path.Combine(gitPath, "Logic"), true);
            }

            // if respective check box is checked then move designated files
            if (cmCheckBox.Checked) moveDirectories("C:\\CartonerManuals", Path.Combine(movableFiles, "CartonerManuals"), fileOverwrite.Checked);
            if (gpCheckBox.Checked) moveDirectories("C:\\GuidedProcedures", Path.Combine(movableFiles, "GuidedProcedures"), fileOverwrite.Checked);
            if (coCheckBox.Checked) moveDirectories("C:\\Changeover", Path.Combine(movableFiles, "Changeover"), fileOverwrite.Checked);

            moveDirectories(movableFiles, gitPath, fileOverwrite.Checked, true);   // move movable files folder to git repo location
            Directory.Delete(extractFolder, true);  // delete temporary directory and contents

            // message box to close the application
            result = MessageBox.Show("Backup Complete. Exit?", "Backup Tool", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (result == DialogResult.Yes) exit_Click(sender, e);  // if user exits, exit

            Console.WriteLine("Step 2 Complete");
            this.Enabled = true;    // enable form input
        }

        #endregion
    }
}