using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JsonToExcel
{
    public partial class JsonToExcel : Form
    {
        private JsonExcelConverter? converter;

        public JsonToExcel()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // Reset UI
            progressBar.Value = 0;
            progressBar.Maximum = 0;
            statusLabel.Text = "Ready.";
            lstLog.Items.Clear();
            txtRootFolder.Clear();

            using var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtRootFolder.Text = dialog.SelectedPath;
                lstLog.Items.Add($"Selected folder: {dialog.SelectedPath}");
            }
        }

        private async void btnConvert_Click(object sender, EventArgs e)
        {
            string rootFolder = txtRootFolder.Text.Trim();
            if (string.IsNullOrEmpty(rootFolder) || !Directory.Exists(rootFolder))
            {
                MessageBox.Show("Please select a valid folder.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string parentFolder = Directory.GetParent(rootFolder)!.FullName;
            string outputFolder = Path.Combine(parentFolder, "ExcelOutputs");
            Directory.CreateDirectory(outputFolder);
            string outputFile = Path.Combine(outputFolder, Path.GetFileName(rootFolder) + ".xlsx");

            lstLog.Items.Clear();

            converter = new JsonExcelConverter();

            // Subscribe to events
            converter.ProgressChanged += (current, total, message) =>
            {
                if (!IsHandleCreated) return;
                this.BeginInvoke(new Action(() =>
                {
                    progressBar.Maximum = total;
                    progressBar.Value = Math.Min(current, total);
                    statusLabel.Text = message;
                }));
            };

            converter.LogMessage += (msg) =>
            {
                if (!IsHandleCreated) return;
                this.BeginInvoke(new Action(() =>
                {
                    lstLog.Items.Add(msg);
                    lstLog.TopIndex = lstLog.Items.Count - 1;
                }));
            };

            converter.Completed += (file) =>
            {
                if (!IsHandleCreated) return;
                this.BeginInvoke(new Action(() =>
                {
                    statusLabel.Text = "Conversion Complete!";
                    progressBar.Value = progressBar.Maximum;

                    if (!string.IsNullOrEmpty(file))
                    {
                        var result = MessageBox.Show(
                            "All JSON files merged into a single sheet!\n\nDo you want to open the ExcelOutputs folder?",
                            "Done", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                        if (result == DialogResult.Yes)
                            System.Diagnostics.Process.Start("explorer.exe", outputFolder);
                    }
                }));
            };

            try
            {
                await Task.Run(() => converter.ConvertFolder(rootFolder, outputFile));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void JsonToExcel_Load(object sender, EventArgs e)
        {
            var contextMenu = new ContextMenuStrip();
            var copyItem = new ToolStripMenuItem("Copy");
            copyItem.Click += (s, ev) =>
            {
                if (lstLog.SelectedItem != null)
                    Clipboard.SetText(lstLog.SelectedItem.ToString() ?? string.Empty);
            };
            contextMenu.Items.Add(copyItem);
            lstLog.ContextMenuStrip = contextMenu;
            lstLog.HorizontalScrollbar = true;
        }

        private void lstLog_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.C && lstLog.SelectedItem != null)
            {
                Clipboard.SetText(lstLog.SelectedItem.ToString() ?? string.Empty);
                e.Handled = true;
            }
        }
    }
}
