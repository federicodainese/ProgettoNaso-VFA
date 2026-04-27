namespace Progetto_Naso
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
            button2 = new Button();
            Macchine = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            dataGridView2 = new DataGridView();
            PRORPIETARI = new Label();
            AggiornaProp = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.Location = new Point(23, 303);
            button2.Name = "button2";
            button2.Size = new Size(105, 92);
            button2.TabIndex = 3;
            button2.Text = "Propietario";
            button2.UseVisualStyleBackColor = true;
            // 
            // Macchine
            // 
            Macchine.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Macchine.Location = new Point(146, 303);
            Macchine.Name = "Macchine";
            Macchine.RightToLeft = RightToLeft.Yes;
            Macchine.Size = new Size(105, 92);
            Macchine.TabIndex = 4;
            Macchine.Text = "Macchine";
            Macchine.UseVisualStyleBackColor = true;
            Macchine.Click += Macchine_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(82, 39);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(70, 86);
            label1.Name = "label1";
            label1.Size = new Size(142, 15);
            label1.TabIndex = 9;
            label1.Text = "MACCHINE IN POSSESSO";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(23, 118);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(228, 156);
            dataGridView2.TabIndex = 10;
            // 
            // PRORPIETARI
            // 
            PRORPIETARI.AutoSize = true;
            PRORPIETARI.Location = new Point(95, 21);
            PRORPIETARI.Name = "PRORPIETARI";
            PRORPIETARI.Size = new Size(86, 15);
            PRORPIETARI.TabIndex = 12;
            PRORPIETARI.Text = "PROPRIETARIO";
            // 
            // AggiornaProp
            // 
            AggiornaProp.BackColor = SystemColors.Info;
            AggiornaProp.Location = new Point(3, 39);
            AggiornaProp.Name = "AggiornaProp";
            AggiornaProp.Size = new Size(33, 23);
            AggiornaProp.TabIndex = 13;
            AggiornaProp.Text = ">";
            AggiornaProp.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64.28572F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35.7142868F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 14;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(dataGridView1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(13, 13);
            panel1.Name = "panel1";
            panel1.Size = new Size(495, 424);
            panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(0, 27);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(493, 394);
            dataGridView1.TabIndex = 7;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(9, 6);
            label2.Name = "label2";
            label2.Size = new Size(41, 20);
            label2.TabIndex = 11;
            label2.Text = "DATI";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel2.Controls.Add(Macchine);
            panel2.Controls.Add(AggiornaProp);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(dataGridView2);
            panel2.Controls.Add(PRORPIETARI);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(comboBox1);
            panel2.Location = new Point(514, 13);
            panel2.Name = "panel2";
            panel2.Size = new Size(273, 424);
            panel2.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button button2;
        private Button Macchine;
        private ComboBox comboBox1;
        private Label label1;
        private DataGridView dataGridView2;
        private Label PRORPIETARI;
        private Button AggiornaProp;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Label label2;
        private Panel panel2;
    }
}
