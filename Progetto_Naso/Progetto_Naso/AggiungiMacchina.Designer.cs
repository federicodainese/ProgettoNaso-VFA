namespace Progetto_Naso
{
    partial class AggiungiMacchina
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Back = new Button();
            checkedListBox1 = new CheckedListBox();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            AGGIUNGI = new Button();
            MacchineVisual = new DataGridView();
            CANCELLA = new Button();
            aggiorna = new Button();
            label4 = new Label();
            textBox2 = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            panel2 = new Panel();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)MacchineVisual).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Back
            // 
            Back.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Back.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Back.Location = new Point(368, 3);
            Back.Name = "Back";
            Back.Size = new Size(97, 44);
            Back.TabIndex = 9;
            Back.Text = "BACK";
            Back.UseVisualStyleBackColor = true;
            Back.Click += Back_Click;
            // 
            // checkedListBox1
            // 
            checkedListBox1.FormattingEnabled = true;
            checkedListBox1.Location = new Point(12, 48);
            checkedListBox1.Name = "checkedListBox1";
            checkedListBox1.Size = new Size(159, 292);
            checkedListBox1.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(188, 45);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 11;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(174, 187);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(140, 23);
            comboBox1.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 12);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 13;
            label1.Text = "SENSORI";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(222, 22);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 14;
            label2.Text = "NOME";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(199, 164);
            label3.Name = "label3";
            label3.Size = new Size(96, 20);
            label3.TabIndex = 15;
            label3.Text = "PROPRIETARI";
            // 
            // AGGIUNGI
            // 
            AGGIUNGI.Location = new Point(114, 339);
            AGGIUNGI.Name = "AGGIUNGI";
            AGGIUNGI.Size = new Size(87, 41);
            AGGIUNGI.TabIndex = 16;
            AGGIUNGI.Text = "AGGIUNGI";
            AGGIUNGI.UseVisualStyleBackColor = true;
            AGGIUNGI.Click += AGGIUNGI_Click;
            // 
            // MacchineVisual
            // 
            MacchineVisual.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MacchineVisual.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            MacchineVisual.Location = new Point(380, 250);
            MacchineVisual.Name = "MacchineVisual";
            MacchineVisual.Size = new Size(462, 232);
            MacchineVisual.TabIndex = 17;
            // 
            // CANCELLA
            // 
            CANCELLA.Location = new Point(9, 339);
            CANCELLA.Name = "CANCELLA";
            CANCELLA.Size = new Size(87, 41);
            CANCELLA.TabIndex = 18;
            CANCELLA.Text = "CANCELLA";
            CANCELLA.UseVisualStyleBackColor = true;
            CANCELLA.Click += CANCELLA_Click;
            // 
            // aggiorna
            // 
            aggiorna.Location = new Point(222, 339);
            aggiorna.Name = "aggiorna";
            aggiorna.Size = new Size(87, 41);
            aggiorna.TabIndex = 19;
            aggiorna.Text = "AGGIORNA";
            aggiorna.UseVisualStyleBackColor = true;
            aggiorna.Click += aggiorna_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(228, 78);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 20;
            label4.Text = "NOTE";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(174, 101);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(140, 49);
            textBox2.TabIndex = 21;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.16035F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.83965F));
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.Size = new Size(848, 494);
            tableLayoutPanel1.TabIndex = 22;
            // 
            // panel2
            // 
            panel2.Controls.Add(Back);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(377, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(468, 488);
            panel2.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(aggiorna);
            panel1.Controls.Add(AGGIUNGI);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(CANCELLA);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(textBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(368, 488);
            panel1.TabIndex = 0;
            // 
            // AggiungiMacchina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 494);
            Controls.Add(MacchineVisual);
            Controls.Add(label1);
            Controls.Add(checkedListBox1);
            Controls.Add(tableLayoutPanel1);
            Name = "AggiungiMacchina";
            Text = "AggiungiMacchina";
            Load += AggiungiMacchina_Load;
            ((System.ComponentModel.ISupportInitialize)MacchineVisual).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Back;
        private CheckedListBox checkedListBox1;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button AGGIUNGI;
        private DataGridView MacchineVisual;
        private Button CANCELLA;
        private Button aggiorna;
        private Label label4;
        private TextBox textBox2;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel2;
        private Panel panel1;
    }
}