namespace tolibicig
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            label1 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Англи = new DataGridViewTextBoxColumn();
            Монгол = new DataGridViewTextBoxColumn();
            Орос = new DataGridViewTextBoxColumn();
            dataGridView2 = new DataGridView();
            colSaved = new DataGridViewButtonColumn();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            label5 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            button6 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 17);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Хайх:";
            label1.Click += jj;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(60, 14);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Хайх үг";
            textBox1.Size = new Size(410, 27);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(538, 18);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(59, 28);
            comboBox1.TabIndex = 2;
            comboBox1.Text = "Бүгд";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(496, 21);
            label2.Name = "label2";
            label2.Size = new Size(36, 20);
            label2.TabIndex = 3;
            label2.Text = "Хэл:";
            label2.Click += label2_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 60);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 4;
            label3.Text = "toli.db · words";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(422, 60);
            label4.Name = "label4";
            label4.Size = new Size(163, 20);
            label4.TabIndex = 5;
            label4.Text = "saved.db · saved_words";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.Control;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Англи, Монгол, Орос });
            dataGridView1.Location = new Point(18, 82);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(390, 258);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Column1
            // 
            Column1.FillWeight = 30F;
            Column1.HeaderText = "№";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Англи
            // 
            Англи.HeaderText = "Агнли";
            Англи.MinimumWidth = 6;
            Англи.Name = "Англи";
            Англи.ReadOnly = true;
            // 
            // Монгол
            // 
            Монгол.HeaderText = "Монгол";
            Монгол.MinimumWidth = 6;
            Монгол.Name = "Монгол";
            Монгол.ReadOnly = true;
            // 
            // Орос
            // 
            Орос.HeaderText = "Орос";
            Орос.MinimumWidth = 6;
            Орос.Name = "Орос";
            Орос.ReadOnly = true;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(192, 255, 192);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.Green;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Control;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { colSaved });
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.Location = new Point(422, 82);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersVisible = false;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(195, 258);
            dataGridView2.TabIndex = 7;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick_1;
            // 
            // colSaved
            // 
            colSaved.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colSaved.HeaderText = "Санасан үгс";
            colSaved.MinimumWidth = 6;
            colSaved.Name = "colSaved";
            colSaved.ReadOnly = true;
            colSaved.Text = "Хоосон";
            colSaved.ToolTipText = "Хоосон";
            // 
            // button1
            // 
            button1.Location = new Point(18, 396);
            button1.Name = "button1";
            button1.Size = new Size(90, 34);
            button1.TabIndex = 8;
            button1.Text = "+ Нэмэх";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(114, 396);
            button2.Name = "button2";
            button2.Size = new Size(90, 34);
            button2.TabIndex = 9;
            button2.Text = "Засах";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(306, 396);
            button3.Name = "button3";
            button3.Size = new Size(100, 34);
            button3.TabIndex = 10;
            button3.Text = "Цэвэрлэх";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(210, 396);
            button4.Name = "button4";
            button4.Size = new Size(90, 34);
            button4.TabIndex = 11;
            button4.Text = "Устгах";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(412, 396);
            button5.Name = "button5";
            button5.Size = new Size(90, 34);
            button5.TabIndex = 12;
            button5.Text = "Санах";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(9, 445);
            label5.Name = "label5";
            label5.Size = new Size(168, 20);
            label5.TabIndex = 13;
            label5.Text = "Нийт: 10 үг · Санасан: 0";
            label5.Click += label5_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(322, 363);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(129, 27);
            textBox2.TabIndex = 14;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(538, 363);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(129, 27);
            textBox3.TabIndex = 15;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(85, 363);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(129, 27);
            textBox4.TabIndex = 16;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(473, 366);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 17;
            label6.Text = "Орос";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 363);
            label7.Name = "label7";
            label7.Size = new Size(51, 20);
            label7.TabIndex = 18;
            label7.Text = "Англи";
            label7.Click += label7_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(237, 363);
            label8.Name = "label8";
            label8.Size = new Size(63, 20);
            label8.TabIndex = 19;
            label8.Text = "Монгол";
            label8.Click += label8_Click;
            // 
            // button6
            // 
            button6.Location = new Point(508, 396);
            button6.Name = "button6";
            button6.Size = new Size(94, 34);
            button6.TabIndex = 20;
            button6.Text = "тухай";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 474);
            Controls.Add(button6);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView2);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Гурван хэлний толь бичиг";
            Load += Form1_Load;
            ClientSizeChanged += Form1_ClientSizeChanged;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DataGridViewButtonColumn colSaved;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Англи;
        private DataGridViewTextBoxColumn Монгол;
        private DataGridViewTextBoxColumn Орос;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Label label5;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button button6;
    }
}
