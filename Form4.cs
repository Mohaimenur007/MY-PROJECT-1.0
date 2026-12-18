using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Supershop_Management
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            UiTheme.Apply(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormProduct formproduct = new FormProduct();
            formproduct.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormSupplier formsupplier = new FormSupplier();
            formsupplier.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            FormCustomer formcustomer = new FormCustomer();
            formcustomer.Show();
            this.Hide();
        }
    }
}
