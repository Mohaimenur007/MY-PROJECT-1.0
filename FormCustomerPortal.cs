using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Supershop_Management
{
    public partial class FormCustomerPortal : Form
    {
        private DataTable orderTable;
        private decimal totalAmount = 0;
        public FormCustomerPortal()
        {
            InitializeComponent();
            UiTheme.Apply(this);
            orderTable = new DataTable();
            InitializeOrderTable();
        }
        private void InitializeOrderTable()
        {
            orderTable.Columns.Add("ProductId");
            orderTable.Columns.Add("ProductName");
            orderTable.Columns.Add("Price");
            orderTable.Columns.Add("Quantity");
            orderTable.Columns.Add("Total");
            dgvOrder.DataSource = orderTable;
        }
        private void LoadProductData()
        {
            string query = "SELECT ProductId, ProductName, Price, Quantity FROM [Users].[dbo].[Products] WHERE Quantity > 0";

            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProductList.DataSource = dt;
            }
        }
        private void FormCustomerPortal_Load(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtProductId.Text))
            {
                string query = "SELECT ProductName, Price FROM [Users].[dbo].[Products] WHERE ProductId = @ProductId";
                using (SqlConnection con = new SqlConnection(Db.ConnectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductId", txtProductId.Text);
                    try
                    {
                        con.Open();
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtProductName.Text = reader["ProductName"].ToString();
                            txtprice.Text = reader["Price"].ToString();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductId.Text) || string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("Please select a product and enter quantity.");
                return;
            }

            int productId, quantity;
            decimal price;
            if (!int.TryParse(txtProductId.Text, out productId) || !decimal.TryParse(txtprice.Text, out price))
            {
                MessageBox.Show("Please pick a product from the list.", "No product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a whole number above 0 for the quantity.", "Quantity", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string productName = txtProductName.Text;

            decimal total = price * quantity;

            // Add product to the order table
            orderTable.Rows.Add(productId, productName, price, quantity, total);
            totalAmount += total;
            txtTotal.Text = totalAmount.ToString("C");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count > 0)
            {
                // Get the selected row
                DataGridViewRow selectedRow = dgvOrder.SelectedRows[0];

                // Calculate the total value for this row
                decimal total = Convert.ToDecimal(selectedRow.Cells["Total"].Value);
                totalAmount -= total;

                // Remove the selected row from the DataTable
                orderTable.Rows.Remove((selectedRow.DataBoundItem as DataRowView).Row);

                // Update the TotalAmount label
                txtTotal.Text = totalAmount.ToString("C");
            }
            else
            {
                // If no row is selected, show the error message
                MessageBox.Show("Please select an item to remove.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtProductId.Clear();
            txtProductName.Clear();
            txtprice.Clear();
            txtQuantity.Clear();
            txtTotal.Clear();
            txtAmountPaid.Clear();
            
            lblChange.Text = "0.00";       // Reset change label

            // Clear order table
            orderTable.Clear();  // Clear any existing order data in DataGridView
            totalAmount = 0;     // 
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (orderTable.Rows.Count == 0)
            {
                MessageBox.Show("Add at least one product to the order first.", "Empty order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amountPaid;
            if (!decimal.TryParse(txtAmountPaid.Text, out amountPaid))
            {
                MessageBox.Show("Please enter the amount paid as a number.", "Amount paid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal change = amountPaid - totalAmount;

            if (change >= 0)
            {
                string problem = SaveOrder();
                if (problem != null)
                {
                    MessageBox.Show(problem, "Payment not saved", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                lblChange.Text = change.ToString("C");
                MessageBox.Show("Payment successful! Change: " + change.ToString("C"));
                PrintReceipt();
                orderTable.Clear();
                totalAmount = 0;
                txtTotal.Clear();
                LoadProductData(); // show the new stock levels
            }
            else
            {
                MessageBox.Show("Insufficient amount. Please enter the correct amount.");
            }

        }
        /// <summary>
        /// Saves every line of the order to OrderDetails and takes the units out of stock, all in one transaction.
        /// Returns null on success, or a message when nothing was saved.
        /// </summary>
        private string SaveOrder()
        {
            using (SqlConnection con = new SqlConnection(Db.ConnectionString))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        foreach (DataRow row in orderTable.Rows)
                        {
                            int productId = Convert.ToInt32(row["ProductId"]);
                            int quantity = Convert.ToInt32(row["Quantity"]);
                            decimal price = Convert.ToDecimal(row["Price"]);

                            SqlCommand stock = new SqlCommand(
                                "UPDATE Products SET Quantity = Quantity - @Qty WHERE ProductId = @Id AND Quantity >= @Qty", con, tx);
                            stock.Parameters.AddWithValue("@Qty", quantity);
                            stock.Parameters.AddWithValue("@Id", productId);
                            if (stock.ExecuteNonQuery() != 1)
                            {
                                tx.Rollback();
                                return "Not enough " + row["ProductName"] + " in stock. Nothing was saved; please lower the quantity.";
                            }

                            SqlCommand line = new SqlCommand(
                                "INSERT INTO OrderDetails (ProductName, Quantity, Price, TotalAmount, OrderDate) VALUES (@Name, @Qty, @Price, @Total, GETDATE())", con, tx);
                            line.Parameters.AddWithValue("@Name", row["ProductName"].ToString());
                            line.Parameters.AddWithValue("@Qty", quantity);
                            line.Parameters.AddWithValue("@Price", price);
                            line.Parameters.AddWithValue("@Total", price * quantity);
                            line.ExecuteNonQuery();
                        }
                        tx.Commit();
                        return null;
                    }
                    catch (Exception ex)
                    {
                        try { tx.Rollback(); } catch (InvalidOperationException) { }
                        return "The order could not be saved: " + ex.Message;
                    }
                }
            }
        }

        private void PrintReceipt()
        {
            string receipt = "Receipt\n";
            receipt += "---------------------------------\n";
            foreach (DataRow row in orderTable.Rows)
            {
                receipt += $"Product: {row["ProductName"]}, Quantity: {row["Quantity"]}, Total: {row["Total"]}\n";
            }
            receipt += "---------------------------------\n";
            receipt += $"Total Amount: {totalAmount:C}\n";
            receipt += $"Amount Paid: {txtAmountPaid.Text}\n";
            receipt += $"Change: {lblChange.Text}\n";
            MessageBox.Show(receipt, "Receipt");
        }

        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Get the selected row (DataRowView)
                DataGridViewRow selectedRow = dgvProductList.Rows[e.RowIndex];

                // Convert DataRowView to DataRow
                DataRow row = (selectedRow.DataBoundItem as DataRowView).Row;

                // Get the selected product details
                txtProductId.Text = row["ProductId"].ToString();
                txtProductName.Text = row["ProductName"].ToString();
                txtprice.Text = row["Price"].ToString();
            }
        }

        private void dgvOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Get the selected row (DataRowView)
                DataGridViewRow selectedRow = dgvOrder.Rows[e.RowIndex];

                // Convert DataRowView to DataRow
                DataRow row = (selectedRow.DataBoundItem as DataRowView).Row;

                // Get the selected order details and display them in textboxes
                txtProductName.Text = row["ProductName"].ToString();
                txtQuantity.Text = row["Quantity"].ToString();
                txtTotal.Text = row["Total"].ToString();

               
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadProductData();
           
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}
