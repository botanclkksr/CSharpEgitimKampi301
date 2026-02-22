using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            EgitimKampiEfTravelDbEntities db = new EgitimKampiEfTravelDbEntities();
            var values = db.Guide.ToList();
            dataGridView1.DataSource = values;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            EgitimKampiEfTravelDbEntities db = new EgitimKampiEfTravelDbEntities();
            var value = dataGridView1.SelectedCells[0].Value.ToString();

            label4.Text = value;

            db.Customer.Remove(db.Customer.Where(x => x.CustomerId.ToString() == value).FirstOrDefault());

        }
    }
}
