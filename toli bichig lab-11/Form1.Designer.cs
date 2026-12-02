namespace toli_bichig_lab_11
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
            label1 = new Label();
            txtSearch = new TextBox();
            label2 = new Label();
            cmbLang = new ComboBox();
            Column3 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            dgvMain = new DataGridView();
            dgvSaved = new DataGridView();
            Column4 = new DataGridViewTextBoxColumn();
            label3 = new Label();
            txtEn = new TextBox();
            label4 = new Label();
            txtMn = new TextBox();
            label5 = new Label();
            txtRu = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            btnMyagmardorj = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 25);
            label1.Name = "label1";
            label1.Size = new Size(32, 15);
            label1.TabIndex = 0;
            label1.Text = "Хайх";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(75, 20);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(530, 23);
            txtSearch.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(620, 25);
            label2.Name = "label2";
            label2.Size = new Size(27, 15);
            label2.TabIndex = 2;
            label2.Text = "Хэл";
            // 
            // cmbLang
            // 
            cmbLang.FormattingEnabled = true;
            cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            cmbLang.Location = new Point(660, 20);
            cmbLang.Name = "cmbLang";
            cmbLang.Size = new Size(95, 23);
            cmbLang.TabIndex = 3;
            // 
            // Column3
            // 
            Column3.HeaderText = "Орос";
            Column3.Name = "Column3";
            // 
            // Column2
            // 
            Column2.HeaderText = "Монгол";
            Column2.Name = "Column2";
            // 
            // Column1
            // 
            Column1.HeaderText = "Англи";
            Column1.Name = "Column1";
            // 
            // dgvMain
            // 
            dgvMain.AllowUserToAddRows = false;
            dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMain.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dgvMain.Location = new Point(12, 61);
            dgvMain.Name = "dgvMain";
            dgvMain.Size = new Size(343, 258);
            dgvMain.TabIndex = 4;
            // 
            // dgvSaved
            // 
            dgvSaved.AllowUserToAddRows = false;
            dgvSaved.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSaved.Columns.AddRange(new DataGridViewColumn[] { Column4 });
            dgvSaved.Location = new Point(365, 61);
            dgvSaved.Name = "dgvSaved";
            dgvSaved.Size = new Size(371, 258);
            dgvSaved.TabIndex = 5;
            // 
            // Column4
            // 
            Column4.HeaderText = "Санасан үгс";
            Column4.Name = "Column4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 345);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 6;
            label3.Text = "Англи";
            // 
            // txtEn
            // 
            txtEn.Location = new Point(65, 342);
            txtEn.Name = "txtEn";
            txtEn.Size = new Size(169, 23);
            txtEn.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(240, 346);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 8;
            label4.Text = "Монгол";
            // 
            // txtMn
            // 
            txtMn.Location = new Point(297, 342);
            txtMn.Name = "txtMn";
            txtMn.Size = new Size(185, 23);
            txtMn.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(488, 346);
            label5.Name = "label5";
            label5.Size = new Size(36, 15);
            label5.TabIndex = 10;
            label5.Text = "Орос";
            // 
            // txtRu
            // 
            txtRu.Location = new Point(530, 342);
            txtRu.Name = "txtRu";
            txtRu.Size = new Size(176, 23);
            txtRu.TabIndex = 11;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(65, 399);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 30);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "+ Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(181, 399);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(110, 30);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "✎ Засах";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(297, 399);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(110, 30);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "🗑 Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(413, 399);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(110, 30);
            btnClear.TabIndex = 15;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(529, 399);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 30);
            btnSave.TabIndex = 16;
            btnSave.Text = "💾 Санах";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 439);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(764, 22);
            statusStrip1.TabIndex = 17;
            statusStrip1.Text = "statuStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(41, 17);
            toolStripStatusLabel1.Text = "Нийт: ";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(59, 17);
            toolStripStatusLabel2.Text = "Санасан :";
            // 
            // btnMyagmardorj
            // 
            btnMyagmardorj.Location = new Point(645, 403);
            btnMyagmardorj.Name = "btnMyagmardorj";
            btnMyagmardorj.Size = new Size(107, 23);
            btnMyagmardorj.TabIndex = 18;
            btnMyagmardorj.Text = "Мягмардорж";
            btnMyagmardorj.UseVisualStyleBackColor = true;
            btnMyagmardorj.Click += btnMyagmardorj_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 461);
            Controls.Add(btnMyagmardorj);
            Controls.Add(statusStrip1);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtRu);
            Controls.Add(label5);
            Controls.Add(txtMn);
            Controls.Add(label4);
            Controls.Add(txtEn);
            Controls.Add(label3);
            Controls.Add(dgvSaved);
            Controls.Add(dgvMain);
            Controls.Add(cmbLang);
            Controls.Add(label2);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Name = "Form1";
            Text = " Толь бичиг";
            ((System.ComponentModel.ISupportInitialize)dgvMain).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSaved).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSearch;
        private Label label2;
        private ComboBox cmbLang;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column1;
        private DataGridView dgvMain;
        private DataGridView dgvSaved;
        private DataGridViewTextBoxColumn Column4;
        private Label label3;
        private TextBox txtEn;
        private Label label4;
        private TextBox txtMn;
        private Label label5;
        private TextBox txtRu;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSave;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private Button btnMyagmardorj;
    }
}
