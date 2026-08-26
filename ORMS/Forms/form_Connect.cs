using System;
using System.IO;
using System.Windows.Forms;
using System.Data.SQLite;
using WinForms = System.Windows.Forms.Application;

namespace ORMS.UI.Forms
{
    public partial class form_Connect : Form
    {
        public string ConnectionString { get; private set; }

        public form_Connect()
        {
            InitializeComponent();
        }

        private void form_Connect_Load(object sender, EventArgs e)
        {
            // 1. Check if we remember a path from a previous run
            string savedPath = Properties.Settings.Default.default_dbdir;

            if (!string.IsNullOrWhiteSpace(savedPath) && File.Exists(savedPath))
            {
                TryConnectAndProceed(savedPath);
                return;
            }

            // 2. Fall back to the default expected install location
            string expectedPath = Path.Combine(WinForms.StartupPath, "db", "orms_db.db");

            if (File.Exists(expectedPath))
            {
                TryConnectAndProceed(expectedPath);
            }
            // else: form stays visible, user clicks "Locate Database" manually
        }

        private void btnLocate_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.InitialDirectory = WinForms.StartupPath;
                dialog.Filter = "DB Files (*.db)|*.db";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    TryConnectAndProceed(dialog.FileName);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void TryConnectAndProceed(string dbPath)
        {
            string connStr = $"Data Source={dbPath};Version=3;";

            try
            {
                using (var testConnection = new SQLiteConnection(connStr))
                {
                    testConnection.Open();
                }

                // Remember this path for next time
                Properties.Settings.Default.default_dbdir = dbPath;
                Properties.Settings.Default.Save();

                ConnectionString = connStr;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not connect to database: {ex.Message}", "Connection Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}