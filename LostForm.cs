using Newtonsoft.Json;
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

namespace project
{

    public partial class LostForm: Form
    {
        List<Item> items = new List<Item>();
        string dataFile;

        Random rnd = new Random();

        public LostForm()
        {
            InitializeComponent();
        }

        private void LostForm_Load(object sender, EventArgs e)
        {
            dataFile = Path.Combine(Application.LocalUserAppDataPath, "Lost_items.json");
            Console.WriteLine("Data file: " + dataFile);
            LoadItemsFromFile();
            RefreshGrid(items);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MainForm mf = new MainForm();
            this.Hide();
            mf.Show();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) return;
            var id = dgvItems.SelectedRows[0].Cells["ID"].Value?.ToString();
            if (string.IsNullOrEmpty(id)) return;
            var item = items.FirstOrDefault(x => x.ID == id);
            if (item == null) return;
            txtID.Text = item.ID;
            txtName.Text = item.ItemName;
            txtDescription.Text = item.Description;
            cmbLocation.SelectedItem = item.Location ?? cmbLocation.Items[0];
            dtpDateLost.Value = item.Date;
            txtReporterName.Text = item.ReporterName;
            txtReporterContact.Text = item.ReporterContact;
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            RefreshGrid(items);
        }

        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            var name = (txtName.Text ?? "").Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter an item name to search (partial names allowed).", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var found = items.Where(x => x.ItemName != null && x.ItemName.IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (found.Count == 0)
            {
                MessageBox.Show("No items matched that name.", "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            RefreshGrid(found);
        }

        private void btnDeleteById_Click(object sender, EventArgs e)
        {
            var id = (txtID.Text ?? "").Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Enter the ID to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var item = items.FirstOrDefault(x => x.ID == id);
            if (item == null)
            {
                MessageBox.Show($"Item with ID {id} not found.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var result = MessageBox.Show($"Are you sure you want to delete item '{item.ItemName}' (ID {id})?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                items.Remove(item);
                SaveItemsToFile();
                RefreshGrid(items);
                MessageBox.Show($"Item {id} deleted.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var name = (txtName.Text ?? "").Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Enter item name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var description = (txtDescription.Text ?? "").Trim();
            var location = cmbLocation.SelectedItem?.ToString() ?? "Other";
            var dateLost = dtpDateLost.Value;
            var reporter = (txtReporterName.Text ?? "").Trim();
            var reporterContact = (txtReporterContact.Text ?? "").Trim();

            string newId = GenerateUniqueFourDigitId();

            var newItem = new Item
            {
                ID = newId,
                ItemName = name,
                Description = description,
                Location = location,
                Date = dateLost,
                ReporterName = reporter,
                ReporterContact = reporterContact
            };

            items.Add(newItem);
            SaveItemsToFile();
            RefreshGrid(items);
            MessageBox.Show($"Saved item with ID: {newId}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
        }
        string GenerateUniqueFourDigitId()
        {
            var existing = new HashSet<string>(items.Select(x => x.ID));
            for (int attempts = 0; attempts < 20000; attempts++)
            {
                int n = rnd.Next(0, 10000); // 0..9999
                string s = n.ToString();
                if (!existing.Contains(s)) return s;
            }
            return 0000.ToString();
        }
        void ClearInputs()
        {
            txtID.Clear();
            txtName.Clear();
            txtDescription.Clear();
            cmbLocation.SelectedIndex = 0;
            dtpDateLost.Value = DateTime.Today;
            txtReporterName.Clear();
            txtReporterContact.Clear();
        }
        void RefreshGrid(List<Item> list)
        {
            dgvItems.DataSource = null;
            var table = list.Select(x => new
            {
                x.ID,
                x.ItemName,
                x.Description,
                x.Location,
                DateLost = x.Date.ToString("yyyy-MM-dd"),
                x.ReporterName,
                x.ReporterContact
            }).ToList();
            dgvItems.DataSource = table;
        }
        void LoadItemsFromFile()
        {
            try
            {
                if (!File.Exists(dataFile))
                {
                    items = new List<Item>();
                    return;
                }
                var json = File.ReadAllText(dataFile);
                items = JsonConvert.DeserializeObject<List<Item>>(json) ?? new List<Item>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load data file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
                items = new List<Item>();
            }
        }
        void SaveItemsToFile()
        {
            try
            {
                var json = JsonConvert.SerializeObject(items, Formatting.Indented);
                File.WriteAllText(dataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
            }
        }

        private void txtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                txtName.Focus();
            }
        }

        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtDescription.Focus();
            }
        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                cmbLocation.Focus();
            }
        }

        private void cmbLocation_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                dtpDateLost.Focus();
            }
        }

        private void dtpDateLost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtReporterName.Focus();
            }
        }

        private void txtReporterName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtReporterContact.Focus();
            }
        }
    }
}
