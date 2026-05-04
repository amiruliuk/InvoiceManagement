namespace InvoiceManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            dataGridView1 = new DataGridView();
            dateTimePicker1 = new DateTimePicker();
            dataGridView2 = new DataGridView();
            button1 = new Button();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            comboBox1 = new ComboBox();
            textBox7 = new TextBox();
            button4 = new Button();
            button5 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            comboBox2 = new ComboBox();
            label12 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(191, 17);
            textBox1.Name = "textBox1";
            textBox1.ScrollBars = ScrollBars.Horizontal;
            textBox1.Size = new Size(233, 31);
            textBox1.TabIndex = 0;
            textBox1.Text = "InvNumber";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(744, 44);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(233, 31);
            textBox2.TabIndex = 2;
            textBox2.Text = "TotalAmount";
            // 
            // button2
            // 
            button2.Location = new Point(1163, 144);
            button2.Name = "button2";
            button2.Size = new Size(218, 67);
            button2.TabIndex = 2;
            button2.Text = "UPdate";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1163, 217);
            button3.Name = "button3";
            button3.Size = new Size(218, 67);
            button3.TabIndex = 2;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 366);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(733, 208);
            dataGridView1.TabIndex = 3;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(742, 7);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(235, 31);
            dateTimePicker1.TabIndex = 4;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(309, 600);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(1140, 225);
            dataGridView2.TabIndex = 5;
            // 
            // button1
            // 
            button1.Location = new Point(995, 12);
            button1.Name = "button1";
            button1.Size = new Size(218, 57);
            button1.TabIndex = 2;
            button1.Text = "Save Invoice";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(192, 104);
            textBox3.Name = "textBox3";
            textBox3.ScrollBars = ScrollBars.Horizontal;
            textBox3.Size = new Size(233, 31);
            textBox3.TabIndex = 0;
            textBox3.Text = "Product Code";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(189, 141);
            textBox4.Name = "textBox4";
            textBox4.ScrollBars = ScrollBars.Horizontal;
            textBox4.Size = new Size(233, 31);
            textBox4.TabIndex = 0;
            textBox4.Text = "Product Name";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(189, 187);
            textBox5.Name = "textBox5";
            textBox5.ScrollBars = ScrollBars.Horizontal;
            textBox5.Size = new Size(233, 31);
            textBox5.TabIndex = 0;
            textBox5.Text = "Quantity";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(189, 224);
            textBox6.Name = "textBox6";
            textBox6.ScrollBars = ScrollBars.Horizontal;
            textBox6.Size = new Size(233, 31);
            textBox6.TabIndex = 0;
            textBox6.Text = "Unit Price";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(761, 102);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(216, 33);
            comboBox1.TabIndex = 6;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(150, 271);
            textBox7.Name = "textBox7";
            textBox7.ScrollBars = ScrollBars.Horizontal;
            textBox7.Size = new Size(435, 31);
            textBox7.TabIndex = 0;
            textBox7.Text = "Descriptions";
            // 
            // button4
            // 
            button4.Location = new Point(587, 235);
            button4.Name = "button4";
            button4.Size = new Size(218, 67);
            button4.TabIndex = 2;
            button4.Text = "Add Details";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click_1;
            // 
            // button5
            // 
            button5.Location = new Point(825, 235);
            button5.Name = "button5";
            button5.Size = new Size(218, 67);
            button5.TabIndex = 2;
            button5.Text = "RemoveDetails";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 20);
            label1.Name = "label1";
            label1.Size = new Size(106, 25);
            label1.TabIndex = 7;
            label1.Text = "Inv Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 107);
            label2.Name = "label2";
            label2.Size = new Size(121, 25);
            label2.TabIndex = 7;
            label2.Text = "Product Code";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 144);
            label3.Name = "label3";
            label3.Size = new Size(126, 25);
            label3.TabIndex = 7;
            label3.Text = "Product Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 190);
            label4.Name = "label4";
            label4.Size = new Size(74, 25);
            label4.TabIndex = 7;
            label4.Text = "Quanity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(50, 227);
            label5.Name = "label5";
            label5.Size = new Size(86, 25);
            label5.TabIndex = 7;
            label5.Text = "Unit Price";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(42, 277);
            label6.Name = "label6";
            label6.Size = new Size(110, 25);
            label6.TabIndex = 7;
            label6.Text = "Descriptions";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(50, 190);
            label7.Name = "label7";
            label7.Size = new Size(74, 25);
            label7.TabIndex = 7;
            label7.Text = "Quanity";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(652, 107);
            label8.Name = "label8";
            label8.Size = new Size(92, 25);
            label8.TabIndex = 7;
            label8.Text = "Entry User";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(603, 44);
            label9.Name = "label9";
            label9.Size = new Size(119, 25);
            label9.TabIndex = 7;
            label9.Text = "Total Amount";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(24, 329);
            label10.Name = "label10";
            label10.Size = new Size(122, 25);
            label10.TabIndex = 7;
            label10.Text = "Invoce Details";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(166, 600);
            label11.Name = "label11";
            label11.Size = new Size(132, 25);
            label11.TabIndex = 7;
            label11.Text = "Product Details";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(191, 65);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(262, 33);
            comboBox2.TabIndex = 8;
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged_1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(34, 65);
            label12.Name = "label12";
            label12.Size = new Size(150, 25);
            label12.TabIndex = 7;
            label12.Text = "Product Selection";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1460, 879);
            Controls.Add(comboBox2);
            Controls.Add(label9);
            Controls.Add(label12);
            Controls.Add(label8);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(dataGridView2);
            Controls.Add(dateTimePicker1);
            Controls.Add(dataGridView1);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox2);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button2;
        private Button button3;
        private DataGridView dataGridView1;
        private DateTimePicker dateTimePicker1;
        private DataGridView dataGridView2;
        private Button button1;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private ComboBox comboBox1;
        private TextBox textBox7;
        private Button button4;
        private Button button5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private ComboBox comboBox2;
        private Label label12;
    }
}
