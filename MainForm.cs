using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

#pragma warning disable CS0414
namespace CopyBoost
{
    public class MainForm : Form
    {
        private TextBox txtSource;
        private TextBox txtDestination;
        private TextBox txtLog;
        private ComboBox cboMode;
        private NumericUpDown numThreads;
        private Button btnBrowseSource;
        private Button btnBrowseDest;
        private Button btnAction;
        private CheckBox chkSubfolders;
        private CheckBox chkReplace;
        private CheckBox chkIgnoreLocked;
        private Label lblStatus;
        private Label lblTime;
        private ProgressBar progressBar;
        private Process currentProcess;
        private bool isRunning;
        private DateTime startTime;
        private Timer updateTimer;
        private List<string> logBuffer = new List<string>();
        private Timer logFlushTimer;
        private long totalBytes;
        private long copiedBytes;
        private int fileCount;
        private string currentSource;
        private string currentDest;
        private long lastCopiedBytes;
        private DateTime lastUpdateTime;
        private double speed;

        public MainForm()
        {
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            InitializeComponents();
            InitializeTimer();
            InitializeLogTimer();
        }

        private void InitializeComponents()
        {
            this.Text = "CopyBoost";
            this.Size = new Size(750, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(45, 45, 48);

            Panel headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 60;
            headerPanel.BackColor = Color.FromArgb(0, 120, 204);
            this.Controls.Add(headerPanel);

            Label lblTitle = new Label();
            lblTitle.Text = "COPYBOOST";
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(200, 35);
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            headerPanel.Controls.Add(lblTitle);

            Label lblJojohSoft = new Label();
            lblJojohSoft.Text = "JojohSoft";
            lblJojohSoft.Location = new Point(640, 20);
            lblJojohSoft.Size = new Size(90, 30);
            lblJojohSoft.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblJojohSoft.ForeColor = Color.Black;
            lblJojohSoft.TextAlign = ContentAlignment.MiddleRight;
            headerPanel.Controls.Add(lblJojohSoft);

            Panel mainPanel = new Panel();
            mainPanel.Location = new Point(15, 75);
            mainPanel.Size = new Size(705, 580);
            mainPanel.BackColor = Color.FromArgb(50, 50, 55);
            this.Controls.Add(mainPanel);

            Label lblSource = new Label();
            lblSource.Text = "ORIGINE";
            lblSource.Location = new Point(15, 20);
            lblSource.Size = new Size(100, 22);
            lblSource.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSource.ForeColor = Color.FromArgb(180, 180, 190);
            mainPanel.Controls.Add(lblSource);

            txtSource = new TextBox();
            txtSource.Location = new Point(15, 45);
            txtSource.Size = new Size(560, 27);
            txtSource.Font = new Font("Segoe UI", 10);
            txtSource.BackColor = Color.FromArgb(60, 60, 65);
            txtSource.ForeColor = Color.White;
            txtSource.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(txtSource);

            btnBrowseSource = new Button();
            btnBrowseSource.Text = "...";
            btnBrowseSource.Location = new Point(585, 43);
            btnBrowseSource.Size = new Size(40, 30);
            btnBrowseSource.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnBrowseSource.BackColor = Color.FromArgb(0, 120, 204);
            btnBrowseSource.ForeColor = Color.White;
            btnBrowseSource.FlatStyle = FlatStyle.Flat;
            btnBrowseSource.Click += (s, e) => {
                ContextMenuStrip menu = new ContextMenuStrip();
                menu.Items.Add("Dossier", null, (a, b) => {
                    using (var dialog = new FolderBrowserDialog())
                    {
                        dialog.Description = "Sélectionner le dossier source";
                        if (dialog.ShowDialog() == DialogResult.OK)
                            txtSource.Text = dialog.SelectedPath;
                    }
                });
                menu.Items.Add("Fichier(s)", null, (a, b) => {
                    using (var dialog = new OpenFileDialog())
                    {
                        dialog.Title = "Sélectionner les fichiers sources";
                        dialog.Multiselect = true;
                        dialog.Filter = "Tous les fichiers (*.*)|*.*";
                        if (dialog.ShowDialog() == DialogResult.OK)
                            txtSource.Text = string.Join("|", dialog.FileNames);
                    }
                });
                menu.Show(btnBrowseSource, new Point(0, btnBrowseSource.Height));
            };
            mainPanel.Controls.Add(btnBrowseSource);

            Label lblDest = new Label();
            lblDest.Text = "DESTINATION";
            lblDest.Location = new Point(15, 90);
            lblDest.Size = new Size(100, 22);
            lblDest.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDest.ForeColor = Color.FromArgb(180, 180, 190);
            mainPanel.Controls.Add(lblDest);

            txtDestination = new TextBox();
            txtDestination.Location = new Point(15, 115);
            txtDestination.Size = new Size(560, 27);
            txtDestination.Font = new Font("Segoe UI", 10);
            txtDestination.BackColor = Color.FromArgb(60, 60, 65);
            txtDestination.ForeColor = Color.White;
            txtDestination.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(txtDestination);

            btnBrowseDest = new Button();
            btnBrowseDest.Text = "...";
            btnBrowseDest.Location = new Point(585, 113);
            btnBrowseDest.Size = new Size(40, 30);
            btnBrowseDest.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnBrowseDest.BackColor = Color.FromArgb(0, 120, 204);
            btnBrowseDest.ForeColor = Color.White;
            btnBrowseDest.FlatStyle = FlatStyle.Flat;
            btnBrowseDest.Click += (s, e) => {
                using (var dialog = new FolderBrowserDialog())
                {
                    dialog.Description = "Sélectionner le dossier destination";
                    dialog.ShowNewFolderButton = true;
                    if (dialog.ShowDialog() == DialogResult.OK)
                        txtDestination.Text = dialog.SelectedPath;
                }
            };
            mainPanel.Controls.Add(btnBrowseDest);

            Panel optPanel = new Panel();
            optPanel.Location = new Point(15, 160);
            optPanel.Size = new Size(670, 85);
            optPanel.BackColor = Color.FromArgb(55, 55, 60);
            mainPanel.Controls.Add(optPanel);

            chkSubfolders = new CheckBox();
            chkSubfolders.Text = "Sous-dossiers";
            chkSubfolders.Location = new Point(10, 8);
            chkSubfolders.Size = new Size(130, 22);
            chkSubfolders.ForeColor = Color.FromArgb(200, 200, 210);
            chkSubfolders.Checked = true;
            chkSubfolders.FlatStyle = FlatStyle.Flat;
            optPanel.Controls.Add(chkSubfolders);

            chkReplace = new CheckBox();
            chkReplace.Text = "Remplacer si plus récent";
            chkReplace.Location = new Point(10, 33);
            chkReplace.Size = new Size(170, 22);
            chkReplace.ForeColor = Color.FromArgb(200, 200, 210);
            chkReplace.Checked = true;
            chkReplace.FlatStyle = FlatStyle.Flat;
            optPanel.Controls.Add(chkReplace);

            chkIgnoreLocked = new CheckBox();
            chkIgnoreLocked.Text = "Ignorer fichiers verrouillés";
            chkIgnoreLocked.Location = new Point(10, 58);
            chkIgnoreLocked.Size = new Size(200, 22);
            chkIgnoreLocked.ForeColor = Color.FromArgb(200, 200, 210);
            chkIgnoreLocked.Checked = false;
            chkIgnoreLocked.FlatStyle = FlatStyle.Flat;
            optPanel.Controls.Add(chkIgnoreLocked);

            Label lblThread = new Label();
            lblThread.Text = "Flux";
            lblThread.Location = new Point(220, 12);
            lblThread.Size = new Size(40, 25);
            lblThread.ForeColor = Color.FromArgb(180, 180, 190);
            optPanel.Controls.Add(lblThread);

            numThreads = new NumericUpDown();
            numThreads.Location = new Point(260, 9);
            numThreads.Size = new Size(70, 27);
            numThreads.Minimum = 1;
            numThreads.Maximum = 128;
            numThreads.Value = 16;
            numThreads.BackColor = Color.FromArgb(60, 60, 65);
            numThreads.ForeColor = Color.White;
            numThreads.BorderStyle = BorderStyle.FixedSingle;
            optPanel.Controls.Add(numThreads);

            cboMode = new ComboBox();
            cboMode.Location = new Point(220, 38);
            cboMode.Size = new Size(110, 27);
            cboMode.Font = new Font("Segoe UI", 9);
            cboMode.BackColor = Color.FromArgb(60, 60, 65);
            cboMode.ForeColor = Color.White;
            cboMode.FlatStyle = FlatStyle.Flat;
            cboMode.Items.AddRange(new object[] { "Standard", "Miroir" });
            cboMode.SelectedIndex = 0;
            optPanel.Controls.Add(cboMode);

            btnAction = new Button();
            btnAction.Text = " LANCER";
            btnAction.Location = new Point(500, 18);
            btnAction.Size = new Size(150, 45);
            btnAction.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnAction.BackColor = Color.FromArgb(0, 180, 80);
            btnAction.ForeColor = Color.White;
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.Cursor = Cursors.Hand;
            btnAction.Click += BtnAction_Click;
            optPanel.Controls.Add(btnAction);

            progressBar = new ProgressBar();
            progressBar.Location = new Point(15, 260);
            progressBar.Size = new Size(670, 20);
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;
            progressBar.Style = ProgressBarStyle.Continuous;
            mainPanel.Controls.Add(progressBar);

            lblStatus = new Label();
            lblStatus.Text = "Prêt";
            lblStatus.Location = new Point(15, 290);
            lblStatus.Size = new Size(250, 25);
            lblStatus.Font = new Font("Segoe UI", 10);
            lblStatus.ForeColor = Color.FromArgb(150, 200, 150);
            mainPanel.Controls.Add(lblStatus);

            lblTime = new Label();
            lblTime.Text = "Temps: 00:00";
            lblTime.Location = new Point(600, 290);
            lblTime.Size = new Size(90, 25);
            lblTime.Font = new Font("Segoe UI", 10);
            lblTime.ForeColor = Color.FromArgb(150, 150, 160);
            lblTime.TextAlign = ContentAlignment.MiddleRight;
            mainPanel.Controls.Add(lblTime);

            txtLog = new TextBox();
            txtLog.Location = new Point(15, 330);
            txtLog.Size = new Size(670, 240);
            txtLog.Multiline = true;
            txtLog.ScrollBars = ScrollBars.Vertical;
            txtLog.ReadOnly = true;
            txtLog.Font = new Font("Consolas", 9);
            txtLog.BackColor = Color.FromArgb(20, 20, 25);
            txtLog.ForeColor = Color.FromArgb(180, 200, 210);
            txtLog.BorderStyle = BorderStyle.FixedSingle;
            mainPanel.Controls.Add(txtLog);

            this.FormClosing += (s, e) => {
                if (currentProcess != null && !currentProcess.HasExited)
                {
                    var result = MessageBox.Show("Transfert en cours. Annuler ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        KillProcessTree(currentProcess.Id);
                    }
                    else
                    {
                        e.Cancel = true;
                    }
                }
            };
        }

        private void InitializeTimer()
        {
            updateTimer = new Timer();
            updateTimer.Interval = 500;
            updateTimer.Tick += (s, e) => {
                TimeSpan elapsed = DateTime.Now - startTime;
                lblTime.Text = $"Temps: {elapsed.Minutes:D2}:{elapsed.Seconds:D2}";
                UpdateSpeed();
            };
        }

        private void InitializeLogTimer()
        {
            logFlushTimer = new Timer();
            logFlushTimer.Interval = 200;
            logFlushTimer.Tick += (s, e) => {
                lock (logBuffer)
                {
                    if (logBuffer.Count > 0)
                    {
                        txtLog.AppendText(string.Join(Environment.NewLine, logBuffer) + Environment.NewLine);
                        txtLog.ScrollToCaret();
                        logBuffer.Clear();
                    }
                }
            };
        }

        private void UpdateSpeed()
        {
            if (totalBytes > 0 && copiedBytes > 0)
            {
                TimeSpan elapsed = DateTime.Now - startTime;
                if (elapsed.TotalSeconds > 1)
                {
                    speed = copiedBytes / elapsed.TotalSeconds;
                }
            }
        }

        private async void BtnAction_Click(object sender, EventArgs e)
        {
            if (isRunning)
            {
                StopTransfer();
                return;
            }

            string source = txtSource.Text.Trim();
            string dest = txtDestination.Text.Trim();

            if (string.IsNullOrEmpty(source))
            {
                MessageBox.Show("Indiquez une source.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(dest))
            {
                MessageBox.Show("Indiquez une destination.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!RobocopyExists()) return;

            txtLog.Clear();
            lblStatus.Text = "Initialisation...";
            lblStatus.ForeColor = Color.Orange;

            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Value = 0;

            isRunning = true;
            btnAction.Text = " STOP";
            btnAction.BackColor = Color.FromArgb(200, 60, 60);
            startTime = DateTime.Now;
            updateTimer.Start();
            logFlushTimer.Start();
            totalBytes = 0;
            copiedBytes = 0;
            fileCount = 0;
            lastCopiedBytes = 0;
            lastUpdateTime = DateTime.Now;
            speed = 0;

            await Task.Run(() => ExecuteRobocopy(source, dest));
        }

        private bool RobocopyExists()
        {
            try
            {
                using (var p = Process.Start(new ProcessStartInfo
                {
                    FileName = "robocopy",
                    Arguments = "/?",
                    CreateNoWindow = true,
                    UseShellExecute = false
                }))
                {
                    p.WaitForExit(100);
                    return true;
                }
            }
            catch
            {
                MessageBox.Show("L'utilitaire robocopy.exe n'est pas disponible.", "Erreur système", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool CheckDiskSpace(string path, long size)
        {
            try
            {
                DriveInfo drive = new DriveInfo(Path.GetPathRoot(path));
                return drive.AvailableFreeSpace >= size;
            }
            catch
            {
                return true;
            }
        }

        private void ExecuteRobocopy(string source, string dest)
        {
            try
            {
                bool isMultiFile = source.Contains("|");
                bool isSingleFile = !isMultiFile && File.Exists(source) && !Directory.Exists(source);
                bool isFolder = !isMultiFile && Directory.Exists(source) && !isSingleFile;

                if (isSingleFile)
                {
                    FileInfo fi = new FileInfo(source);
                    if (!CheckDiskSpace(dest, fi.Length))
                    {
                        BeginInvoke(new Action(() => {
                            MessageBox.Show("Espace disque insuffisant pour la copie.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            EndTransfer(-1);
                        }));
                        return;
                    }

                    string fileName = Path.GetFileName(source);
                    string destFile = Path.Combine(dest, fileName);
                    totalBytes = fi.Length;
                    currentSource = source;
                    currentDest = destFile;

                    BeginInvoke(new Action(() => {
                        txtLog.AppendText("Copie du fichier: " + fileName + Environment.NewLine);
                        txtLog.AppendText("Taille: " + (totalBytes / 1048576.0).ToString("F1") + " Mo" + Environment.NewLine);
                        txtLog.AppendText(new string('=', 60) + Environment.NewLine);
                        progressBar.Style = ProgressBarStyle.Continuous;
                    }));

                    System.Threading.Thread copyThread = new System.Threading.Thread(() => {
                        try
                        {
                            File.Copy(source, destFile, true);
                            BeginInvoke(new Action(() => {
                                copiedBytes = totalBytes;
                                fileCount = 1;
                                UpdateProgress();
                                lblStatus.Text = "Terminé";
                                lblStatus.ForeColor = Color.FromArgb(150, 200, 150);
                                progressBar.Value = 100;
                                txtLog.AppendText(Environment.NewLine + ">>> TRANSFERT TERMINE" + Environment.NewLine);
                                txtLog.AppendText("Temps total: " + (DateTime.Now - startTime).ToString(@"mm\:ss") + Environment.NewLine);
                                EndTransfer(1);
                            }));
                        }
                        catch (IOException ex)
                        {
                            BeginInvoke(new Action(() => {
                                txtLog.AppendText("ERREUR: " + ex.Message + Environment.NewLine);
                                if (ex.Message.Contains("verrouillé") || ex.Message.Contains("locked"))
                                {
                                    txtLog.AppendText("Le fichier est peut-être ouvert par un autre programme." + Environment.NewLine);
                                }
                                lblStatus.Text = "Erreur";
                                lblStatus.ForeColor = Color.FromArgb(255, 150, 150);
                                EndTransfer(8);
                            }));
                        }
                        catch (Exception ex)
                        {
                            BeginInvoke(new Action(() => {
                                txtLog.AppendText("ERREUR: " + ex.Message + Environment.NewLine);
                                lblStatus.Text = "Erreur";
                                lblStatus.ForeColor = Color.FromArgb(255, 150, 150);
                                EndTransfer(-1);
                            }));
                        }
                    });
                    copyThread.IsBackground = true;
                    copyThread.Start();

                    updateTimer = new Timer();
                    updateTimer.Interval = 200;
                    updateTimer.Tick += (s, ev) => {
                        if (File.Exists(currentDest))
                        {
                            FileInfo fiDest = new FileInfo(currentDest);
                            copiedBytes = fiDest.Length;
                            if (copiedBytes > totalBytes) copiedBytes = totalBytes;
                            fileCount = 1;
                            UpdateProgress();
                        }
                    };
                    updateTimer.Start();
                    return;
                }

                List<string> args = new List<string>();

                if (isMultiFile)
                {
                    string[] files = source.Split('|');
                    string dir = Path.GetDirectoryName(files[0]);
                    args.Add("\"" + dir + "\"");
                    args.Add("\"" + dest + "\"");
                    foreach (string f in files)
                        args.Add("\"" + Path.GetFileName(f) + "\"");
                    if (chkSubfolders.Checked) args.Add("/E");
                }
                else if (isFolder)
                {
                    string folderName = Path.GetDirectoryName(source);
                    if (string.IsNullOrEmpty(folderName)) folderName = source;
                    string destFolder = Path.Combine(dest, folderName);
                    args.Add("\"" + source + "\"");
                    args.Add("\"" + destFolder + "\"");
                    if (chkSubfolders.Checked) args.Add("/E");
                }
                else
                {
                    args.Add("\"" + source + "\"");
                    args.Add("\"" + dest + "\"");
                    if (chkSubfolders.Checked) args.Add("/E");
                }

                if (chkReplace.Checked) args.Add("/XO");
                if (cboMode.SelectedIndex == 1) args.Add("/MIR");

                if (chkIgnoreLocked.Checked)
                {
                    args.Add("/R:0 /W:0");
                }
                else
                {
                    args.Add("/R:3 /W:5");
                }

                args.Add("/MT:" + numThreads.Value);
                args.Add("/NP");
                args.Add("/V");

                string cmdLine = string.Join(" ", args);
                BeginInvoke(new Action(() => {
                    txtLog.AppendText("robocopy " + cmdLine + Environment.NewLine);
                    txtLog.AppendText(new string('=', 60) + Environment.NewLine);
                }));

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "robocopy.exe",
                    Arguments = cmdLine,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };

                currentProcess = new Process { StartInfo = psi };
                currentProcess.OutputDataReceived += (s, e) => ParseRobocopyOutput(e.Data);
                currentProcess.ErrorDataReceived += (s, e) => ParseRobocopyOutput(e.Data);

                currentProcess.Start();
                currentProcess.BeginOutputReadLine();
                currentProcess.BeginErrorReadLine();
                currentProcess.WaitForExit();

                int exitCode = currentProcess.ExitCode;
                BeginInvoke(new Action(() => EndTransfer(exitCode)));
            }
            catch (System.ComponentModel.Win32Exception)
            {
                BeginInvoke(new Action(() => {
                    EndTransfer(-1);
                    txtLog.AppendText("[ERREUR CRITIQUE] Impossible d'exécuter robocopy.exe." + Environment.NewLine);
                }));
            }
            catch (Exception ex)
            {
                BeginInvoke(new Action(() => {
                    EndTransfer(-1);
                    txtLog.AppendText("[ERREUR INCONNUE] " + ex.Message + Environment.NewLine);
                }));
            }
        }

        private void ParseRobocopyOutput(string line)
        {
            if (string.IsNullOrEmpty(line)) return;

            lock (logBuffer)
            {
                logBuffer.Add(line);
                if (logBuffer.Count > 500)
                {
                    logBuffer.RemoveRange(0, 100);
                }
            }

            if (line.Contains("Nouveau fichier"))
            {
                Match match = Regex.Match(line, @"Nouveau fichier\s+([\d\.]+)\s+([mk])", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    double size = double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    string unit = match.Groups[2].Value.ToLower();
                    long bytes = unit == "m" ? (long)(size * 1048576) : (long)(size * 1024);
                    copiedBytes += bytes;
                    fileCount++;
                    UpdateProgress();
                }
            }

            if (line.Contains("Octets :") || line.Contains("Bytes :"))
            {
                Match match = Regex.Match(line, @"Octets :\s*([\d\.]+)\s*([kmg])?", RegexOptions.IgnoreCase);
                if (!match.Success) match = Regex.Match(line, @"Bytes :\s*([\d\.]+)\s*([kmg])?", RegexOptions.IgnoreCase);
                if (match.Success)
                {
                    double size = double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    string unit = match.Groups[2].Value.ToLower();
                    if (string.IsNullOrEmpty(unit))
                    {
                        totalBytes = (long)size;
                    }
                    else if (unit == "k") totalBytes = (long)(size * 1024);
                    else if (unit == "m") totalBytes = (long)(size * 1048576);
                    else if (unit == "g") totalBytes = (long)(size * 1073741824);
                    UpdateProgress();
                }
            }
        }

        private void StopTransfer()
        {
            if (currentProcess != null && !currentProcess.HasExited)
            {
                KillProcessTree(currentProcess.Id);
            }
            EndTransfer(-2);
        }

        private void EndTransfer(int exitCode)
        {
            isRunning = false;
            updateTimer?.Stop();
            logFlushTimer?.Stop();

            lock (logBuffer)
            {
                if (logBuffer.Count > 0)
                {
                    txtLog.AppendText(string.Join(Environment.NewLine, logBuffer) + Environment.NewLine);
                    logBuffer.Clear();
                }
            }

            btnAction.Text = " LANCER";
            btnAction.BackColor = Color.FromArgb(0, 180, 80);
            progressBar.Style = ProgressBarStyle.Continuous;

            if (exitCode >= 0 && exitCode <= 7)
            {
                progressBar.Value = 100;
                lblStatus.ForeColor = Color.FromArgb(100, 255, 100);

                switch (exitCode)
                {
                    case 0:
                        lblStatus.Text = "Terminé (Déjà synchronisé)";
                        break;
                    case 1:
                        lblStatus.Text = "Copié avec succès";
                        break;
                    case 2:
                    case 3:
                        lblStatus.Text = "Terminé (Fichiers supp. détectés)";
                        break;
                    default:
                        lblStatus.Text = "Terminé avec succès";
                        break;
                }
            }
            else
            {
                progressBar.Value = 0;
                lblStatus.ForeColor = Color.FromArgb(255, 100, 100);

                if (exitCode == -2)
                {
                    lblStatus.Text = "Opération annulée";
                    txtLog.AppendText("[INFO] Transfert stoppé par l'utilisateur." + Environment.NewLine);
                }
                else if (exitCode == 8)
                {
                    lblStatus.Text = "Échec partiel (Erreurs de copie)";
                    txtLog.AppendText("[ALERTE] Certains fichiers n'ont pas pu être copiés." + Environment.NewLine);
                }
                else
                {
                    lblStatus.Text = "Interrompu / Échec critique";
                    txtLog.AppendText("[INFO] Code d'erreur : " + exitCode + Environment.NewLine);
                }
            }

            UpdateProgress();
        }

        private void UpdateProgress()
        {
            int percent = 0;
            if (totalBytes > 0)
            {
                percent = (int)((copiedBytes * 100) / totalBytes);
                if (percent > 100) percent = 100;
            }
            progressBar.Value = Math.Min(percent, 100);
        }

        private string FormatSize(long bytes)
        {
            if (bytes >= 1073741824)
                return (bytes / 1073741824.0).ToString("F1") + " Go";
            if (bytes >= 1048576)
                return (bytes / 1048576.0).ToString("F1") + " Mo";
            if (bytes >= 1024)
                return (bytes / 1024.0).ToString("F1") + " Ko";
            return bytes + " o";
        }

        private void KillProcessTree(int pid)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "taskkill",
                    Arguments = $"/PID {pid} /T /F",
                    CreateNoWindow = true,
                    UseShellExecute = false
                })?.WaitForExit();
            }
            catch { }
        }
    }
}
#pragma warning restore CS0414