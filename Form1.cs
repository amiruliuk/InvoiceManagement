using System;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InvoiceManagement
{
    public partial class Form1 : Form
    {
        private DataAccess _dataAccess;
        private int _currentInvoiceId = 0;
        private DataTable _detailsTable;


        public Form1()
        {
            InitializeComponent();
            _dataAccess = new DataAccess("Data Source=localhost,14033;Persist Security Info=True;User ID=sa;Password=StrongP@ssw0rd123;Encrypt=False");
            InitializeDetailsTable();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string invoiceNumber = "INV" + DateTime.Now.ToString("yyyyMMddHHmmss");
            textBox1.Text = invoiceNumber;

            LoadAllInvoices();
            LoadUsers();
            LoadProducts();
            ClearForm();
        }

        private void InitializeDetailsTable()
        {
            _detailsTable = new DataTable();
            _detailsTable.Columns.Add("ProductCode", typeof(string));
            _detailsTable.Columns.Add("ProductName", typeof(string));
            _detailsTable.Columns.Add("Quantity", typeof(int));
            _detailsTable.Columns.Add("UnitPrice", typeof(decimal));
            _detailsTable.Columns.Add("LineTotal", typeof(decimal));
            _detailsTable.Columns.Add("Description", typeof(string));

            dataGridView2.DataSource = _detailsTable;

            // Set column headers
            dataGridView2.Columns["ProductCode"].HeaderText = "Product Code";
            dataGridView2.Columns["ProductName"].HeaderText = "Product Name";
            dataGridView2.Columns["Quantity"].HeaderText = "Quantity";
            dataGridView2.Columns["UnitPrice"].HeaderText = "Unit Price";
            dataGridView2.Columns["LineTotal"].HeaderText = "Line Total";
            dataGridView2.Columns["Description"].HeaderText = "Description";

            dataGridView2.Columns["LineTotal"].ReadOnly = true;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadAllInvoices()
        {
            DataTable dt = _dataAccess.GetAllInvoices();
            dataGridView1.DataSource = dt;

            if (dataGridView1.Columns.Count > 0)
            {
                if (dataGridView1.Columns.Contains("InvoiceID"))
                    dataGridView1.Columns["InvoiceID"].HeaderText = "ID";
                if (dataGridView1.Columns.Contains("InvoiceNumber"))
                    dataGridView1.Columns["InvoiceNumber"].HeaderText = "Invoice No";
                if (dataGridView1.Columns.Contains("InvoiceDate"))
                    dataGridView1.Columns["InvoiceDate"].HeaderText = "Invoice Date";
                if (dataGridView1.Columns.Contains("TotalAmount"))
                    dataGridView1.Columns["TotalAmount"].HeaderText = "Total Amount";
                if (dataGridView1.Columns.Contains("CreatedByName"))
                    dataGridView1.Columns["CreatedByName"].HeaderText = "Created By";
            }

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadUsers()
        {
            DataTable dt = _dataAccess.GetAllUsers();
            comboBox1.DataSource = dt;
            comboBox1.DisplayMember = "FullName";
            comboBox1.ValueMember = "UserID";
        }
        private void LoadProducts()
        {
            DataTable dt = _dataAccess.GetAllProducts();
            comboBox2.DataSource = dt;
            comboBox2.DisplayMember = "ProductName";
            comboBox2.ValueMember = "ProductID";

            // Optional: Add a "Select Product" default item
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
        }


        // Product selection from ComboBox
        private void comboBox2_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboBox2.SelectedValue != null && comboBox2.SelectedValue is int)
            {
                DataTable dt = _dataAccess.GetProductById(Convert.ToInt32(comboBox2.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    // Auto-fill Product Code and Unit Price
                    textBox3.Text = dt.Rows[0]["ProductCode"].ToString();
                    textBox4.Text = dt.Rows[0]["ProductName"].ToString();
                    textBox6.Text = dt.Rows[0]["UnitPrice"].ToString();

                    // Set quantity to 1 by default
                    if (string.IsNullOrWhiteSpace(textBox5.Text))
                    {
                        textBox5.Text = "1";
                    }
                }
            }
        }

        // Quantity TextBox Validation - Only numeric and positive numbers
        private void textBox5_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            // Allow only digits and control keys (backspace, delete, etc.)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Please enter only numbers!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void textBox5_TextChanged_1(object sender, EventArgs e)
        {
            // Validate quantity when text changes
            if (!string.IsNullOrWhiteSpace(textBox5.Text))
            {
                if (int.TryParse(textBox5.Text, out int quantity))
                {
                    if (quantity <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than 0!", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox5.Text = "1";
                        textBox5.SelectAll();
                    }
                    else if (quantity > 99999)
                    {
                        MessageBox.Show("Quantity cannot exceed 99,999!", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        textBox5.Text = "99999";
                        textBox5.SelectAll();
                    }
                }
                else
                {
                    textBox5.Text = "1";
                }
            }
        }

        private void textBox5_Leave_1(object sender, EventArgs e)
        {
            // Set default value if empty
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                textBox5.Text = "1";
            }
        }

        private void ClearForm()
        {
            // textBox1.Clear(); // Invoice Number
            textBox2.Clear(); // Total Amount
            textBox3.Clear(); // Product Code
            textBox4.Clear(); // Product Name
            textBox5.Clear(); // Quantity
            textBox6.Clear(); // Unit Price
            textBox7.Clear(); // Description
            comboBox1.SelectedIndex = -1;
            _detailsTable.Clear();
            _currentInvoiceId = 0;
            button1.Text = "Save Invoice";
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;
            textBox1.Focus();
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in _detailsTable.Rows)
            {
                total += Convert.ToDecimal(row["LineTotal"]);
            }
            textBox2.Text = total.ToString("N2");
        }

        // Add Detail button
        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate detail inputs
                if (string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Please enter Product Code", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox4.Text))
                {
                    MessageBox.Show("Please enter Product Name", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox4.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox5.Text))
                {
                    MessageBox.Show("Please enter Quantity", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox5.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(textBox6.Text))
                {
                    MessageBox.Show("Please enter Unit Price", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox6.Focus();
                    return;
                }

                int quantity = Convert.ToInt32(textBox5.Text);

                decimal unitPrice = Convert.ToDecimal(textBox6.Text);

                decimal lineTotal = quantity * unitPrice;

                // Add to details table
                DataRow newRow = _detailsTable.NewRow();
                newRow["ProductCode"] = textBox3.Text.Trim();
                newRow["ProductName"] = textBox4.Text.Trim();
                newRow["Quantity"] = quantity;
                newRow["UnitPrice"] = unitPrice;
                newRow["LineTotal"] = lineTotal;
                newRow["Description"] = textBox7.Text.Trim();
                _detailsTable.Rows.Add(newRow);

                // Clear detail fields
                textBox3.Clear();
                textBox4.Clear();
                textBox5.Clear();
                textBox6.Clear();
                textBox7.Clear();

                // Calculate and update total
                CalculateTotal();

                MessageBox.Show("Product added to invoice!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox3.Focus();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers in Quantity and Unit Price fields!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Remove Detail button
        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow != null)
            {
                DialogResult result = MessageBox.Show("Remove this product from invoice?",
                    "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    dataGridView2.Rows.RemoveAt(dataGridView2.CurrentRow.Index);
                    CalculateTotal();
                    MessageBox.Show("Product removed!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Please select a product to remove!", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Save Invoice button
        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Validate master data
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please enter Invoice Number", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                if (comboBox1.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select Created By", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    comboBox1.Focus();
                    return;
                }

                if (_detailsTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please add at least one product to the invoice!",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Prepare invoice data
                string invoiceNumber = textBox1.Text.Trim();
                decimal totalAmount = Convert.ToDecimal(textBox2.Text);
                int createdBy = Convert.ToInt32(comboBox1.SelectedValue);

                // Prepare details list
                var details = new System.Collections.Generic.List<InvoiceDetail>();
                foreach (DataRow row in _detailsTable.Rows)
                {
                    details.Add(new InvoiceDetail
                    {
                        ProductCode = row["ProductCode"].ToString(),
                        ProductName = row["ProductName"].ToString(),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                        LineTotal = Convert.ToDecimal(row["LineTotal"]),
                        Description = row["Description"].ToString()
                    });
                }

                // Save complete invoice with details
                int invoiceId = _dataAccess.SaveCompleteInvoice(invoiceNumber, totalAmount, createdBy, details);

                if (invoiceId > 0)
                {
                    MessageBox.Show($"Invoice #{invoiceNumber} saved successfully with {details.Count} products!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllInvoices();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to save invoice!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Update Invoice button
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentInvoiceId == 0)
                {
                    MessageBox.Show("Please select an invoice to update!", "Information",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Validate master data
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please enter Invoice Number", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                if (_detailsTable.Rows.Count == 0)
                {
                    MessageBox.Show("Please add at least one product to the invoice!",
                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Prepare invoice data
                string invoiceNumber = textBox1.Text.Trim();
                decimal totalAmount = Convert.ToDecimal(textBox2.Text);

                // Prepare details list
                var details = new System.Collections.Generic.List<InvoiceDetail>();
                foreach (DataRow row in _detailsTable.Rows)
                {
                    details.Add(new InvoiceDetail
                    {
                        ProductCode = row["ProductCode"].ToString(),
                        ProductName = row["ProductName"].ToString(),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                        LineTotal = Convert.ToDecimal(row["LineTotal"]),
                        Description = row["Description"].ToString()
                    });
                }

                // Update complete invoice
                bool result = _dataAccess.UpdateCompleteInvoice(_currentInvoiceId, invoiceNumber, totalAmount, details);

                if (result)
                {
                    MessageBox.Show($"Invoice #{invoiceNumber} updated successfully with {details.Count} products!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAllInvoices();
                    ClearForm();
                    button1.Enabled = true;
                    button2.Enabled = false;
                    button3.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Failed to update invoice!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete Invoice button
        private void button3_Click(object sender, EventArgs e)
        {
            if (_currentInvoiceId == 0)
            {
                MessageBox.Show("Please select an invoice to delete!", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this invoice? All products will also be deleted.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int rowsAffected = _dataAccess.DeleteInvoice(_currentInvoiceId);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Invoice deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAllInvoices();
                        ClearForm();
                        button1.Enabled = true;
                        button2.Enabled = false;
                        button3.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete invoice!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // New Invoice button
        private void button6_Click_1(object sender, EventArgs e)
        {
            ClearForm();
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = true;
            button5.Enabled = true;
        }

        // Clear Details button
        private void button7_Click_1(object sender, EventArgs e)
        {
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox3.Focus();
        }

        // Load invoice data when clicking on grid
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                _currentInvoiceId = Convert.ToInt32(row.Cells["InvoiceID"].Value);
                textBox1.Text = row.Cells["InvoiceNumber"].Value.ToString();
                textBox2.Text = row.Cells["TotalAmount"].Value.ToString();

                // Load invoice details
                LoadInvoiceDetailsForEdit(_currentInvoiceId);

                button1.Enabled = false;
                button2.Enabled = true;
                button3.Enabled = true;
                button4.Enabled = true;
                button5.Enabled = true;
            }
        }

        private void LoadInvoiceDetailsForEdit(int invoiceId)
        {
            DataTable dt = _dataAccess.GetInvoiceDetails(invoiceId);
            _detailsTable.Clear();

            foreach (DataRow row in dt.Rows)
            {
                DataRow newRow = _detailsTable.NewRow();
                newRow["ProductCode"] = row["ProductCode"].ToString();
                newRow["ProductName"] = row["ProductName"].ToString();
                newRow["Quantity"] = Convert.ToInt32(row["Quantity"]);
                newRow["UnitPrice"] = Convert.ToDecimal(row["UnitPrice"]);
                newRow["LineTotal"] = Convert.ToDecimal(row["LineTotal"]);
                newRow["Description"] = row["Description"].ToString();
                _detailsTable.Rows.Add(newRow);
            }
        }

    



        // Search functionality
        //private void textBox8_TextChanged(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(textBox8.Text))
        //    {
        //        LoadAllInvoices();
        //    }
        //    else
        //    {
        //        DataTable dt = _dataAccess.SearchInvoices(textBox8.Text);
        //        dataGridView1.DataSource = dt;
        //    }
        //}
    }

    // Helper class for invoice detail
    public class InvoiceDetail
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
        public string Description { get; set; }
    }
}