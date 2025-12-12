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
using Newtonsoft;

namespace project
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            update_Count();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LostForm lf = new LostForm();
            this.Hide();
            lf.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FoundForm ff = new FoundForm();
            this.Hide();
            ff.Show();
        }
        void update_Count()
        {
            string lostFile = Path.Combine(Application.LocalUserAppDataPath, "Lost_items.json");
            int totalLost = 0;
            if (File.Exists(lostFile))
            {
                var json = File.ReadAllText(lostFile);
                var lostList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Item>>(json)
                ?? new List<Item>();
                totalLost = lostList.Count;
            }
            LostNumber.Text = totalLost.ToString();
            string foundFile = Path.Combine(Application.LocalUserAppDataPath, "Found_items.json");
            int totalFound = 0;
            if (File.Exists(foundFile))
            {
                var jsonFound = File.ReadAllText(foundFile);
                var foundList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Item>>(jsonFound)
                ?? new List<Item>();
                totalFound = foundList.Count;
            }
            FoundNumber.Text = totalFound.ToString();
        }
    }
}
