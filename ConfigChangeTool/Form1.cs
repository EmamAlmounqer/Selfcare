using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ConfigChangeTool
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // This method is intentionally left blank for now.
            // You can add any initialization code here if needed.
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    lblFolderPath.Text = folderDialog.SelectedPath;
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string folderPath = lblFolderPath.Text;

            if (string.IsNullOrEmpty(folderPath) || !Directory.Exists(folderPath))
            {
                MessageBox.Show("Please select a valid folder path.", "Invalid Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ProcessFolder(folderPath);
        }

        private void ProcessFolder(string folderPath)
        {
            try
            {
                txtLog.Clear();
                var configFiles = Directory.GetFiles(folderPath, "web.config", SearchOption.AllDirectories);
                foreach (var configFile in configFiles)
                {
                    BackupAndModifyConfig(configFile);
                }

                MessageBox.Show("Processing complete!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Error: {ex.Message}\n");
            }
        }

        private void BackupAndModifyConfig(string configFilePath)
        {
            try
            {
                // Backup the config file
                string backupFilePath = configFilePath + ".backup_" + DateTime.Now.ToString("yyyyMMddHHmmss");
                File.Copy(configFilePath, backupFilePath, true);

                // Load and modify the XML
                var configXml = XDocument.Load(configFilePath);
                bool isModified = false;

                // Find all HTTP endpoints and update them to HTTPS
                foreach (var element in configXml.Descendants().Where(e => e.Value.Contains("http://")))
                {
                    element.Value = element.Value.Replace("http://", "https://");
                    isModified = true;
                }

                if (isModified)
                {
                    configXml.Save(configFilePath); // Save changes
                    txtLog.AppendText($"Modified: {configFilePath}\n");
                }
                else
                {
                    txtLog.AppendText($"No changes: {configFilePath}\n");
                }
            }
            catch (Exception ex)
            {
                txtLog.AppendText($"Error modifying {configFilePath}: {ex.Message}\n");
            }
        }
    }
}
