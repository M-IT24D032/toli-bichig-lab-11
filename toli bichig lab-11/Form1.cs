using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace toli_bichig_lab_11
{
    public partial class Form1 : Form
    {
        string toliConn = $"Data Source={Path.Combine(Application.StartupPath, "toli.db")};Version=3;";
        string savedConn = $"Data Source={Path.Combine(Application.StartupPath, "saved.db")};Version=3;";
        string mainTable = "";
        string savedTable = "";
        int selectedMainId = -1;
        int selectedSavedId = -1;
        string activeGrid = "main"; // "main" эсвэл "saved"

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;

            dgvMain.CellClick += dgvMain_CellClick;
            dgvSaved.CellClick += dgvSaved_CellClick;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbLang.SelectedIndexChanged += cmbLang_SelectedIndexChanged;

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnSave.Click += btnSave_Click;
            btnClear.Click += btnClear_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtEn.Enabled = true;
            txtMn.Enabled = true;
            txtRu.Enabled = true;
            txtEn.ReadOnly = false;
            txtMn.ReadOnly = false;
            txtRu.ReadOnly = false;

            if (cmbLang.Items.Count == 0)
            {
                cmbLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
            }
            cmbLang.SelectedIndex = 0;

            mainTable = GetFirstTableName(toliConn);
            if (string.IsNullOrWhiteSpace(mainTable))
            {
                mainTable = "words";
                EnsureDefaultTable(toliConn, mainTable, seedNumbers: true);
            }

            savedTable = GetFirstTableName(savedConn);
            if (string.IsNullOrWhiteSpace(savedTable))
            {
                savedTable = "words";
                EnsureDefaultTable(savedConn, savedTable, seedNumbers: false);
            }

            LoadMainWords();
            LoadSavedWords();
        }

        private string GetFirstTableName(string connStr)
        {
            using (var conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = "SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%' LIMIT 1;";
                var result = new SQLiteCommand(sql, conn).ExecuteScalar();
                return result != null ? result.ToString() : "";
            }
        }

        private string QuoteName(string name)
        {
            return "\"" + name.Replace("\"", "\"\"") + "\"";
        }

        private string FindColumnName(DataTable dt, params string[] candidates)
        {
            foreach (DataColumn col in dt.Columns)
            {
                string lower = col.ColumnName.ToLower();
                foreach (string c in candidates)
                {
                    if (lower.Contains(c.ToLower()))
                    {
                        return col.ColumnName;
                    }
                }
            }
            return "";
        }

        private void HideIdColumn(DataGridView grid)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Name.Equals("id", StringComparison.OrdinalIgnoreCase) ||
                    col.HeaderText.Equals("id", StringComparison.OrdinalIgnoreCase) ||
                    col.DataPropertyName.Equals("id", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = false;
                }
            }
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.RowHeadersVisible = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;

            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (!col.Visible) continue;

                string prop = col.DataPropertyName.ToLower();
                string name = col.Name.ToLower();
                string combined = prop + " " + name;

                if (combined.Contains("saved_at") || combined.Contains("_at") || combined.Contains("date") || combined.Contains("time") || combined.Contains("огноо"))
                    col.HeaderText = "Санасан огноо";
                else if (combined.Contains("eng") || combined.Contains("en") || combined.Contains("англи"))
                    col.HeaderText = "Англи";
                else if (combined.Contains("mon") || combined.Contains("mn") || combined.Contains("монгол"))
                    col.HeaderText = "Монгол";
                else if (combined.Contains("rus") || combined.Contains("ru") || combined.Contains("орос"))
                    col.HeaderText = "Орос";
            }
        }

        private void EnsureDefaultTable(string connStr, string tableName, bool seedNumbers)
        {
            using (var conn = new SQLiteConnection(connStr))
            {
                conn.Open();
                string sql = $"CREATE TABLE IF NOT EXISTS {QuoteName(tableName)} (" +
                             "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
                             "en TEXT, " +
                             "mn TEXT, " +
                             "ru TEXT);";
                new SQLiteCommand(sql, conn).ExecuteNonQuery();

                string countSql = $"SELECT COUNT(*) FROM {QuoteName(tableName)};";
                long count = (long)new SQLiteCommand(countSql, conn).ExecuteScalar();
                if (count == 0 && seedNumbers)
                {
                    string insertSql = $"INSERT INTO {QuoteName(tableName)} (en, mn, ru) VALUES " +
                                       "('one', 'нэг', 'один'), " +
                                       "('two', 'хоёр', 'два'), " +
                                       "('three', 'гурав', 'три'), " +
                                       "('four', 'дөрөв', 'четыре'), " +
                                       "('five', 'тав', 'пять'), " +
                                       "('six', 'зургаа', 'шесть'), " +
                                       "('seven', 'долоо', 'семь'), " +
                                       "('eight', 'найм', 'восемь'), " +
                                       "('nine', 'ес', 'девять'), " +
                                       "('ten', 'арав', 'десять');";
                    new SQLiteCommand(insertSql, conn).ExecuteNonQuery();
                }
            }
        }

        private void LoadMainWords(string keyword = "")
        {
            if (string.IsNullOrWhiteSpace(mainTable))
            {
                mainTable = "words";
                EnsureDefaultTable(toliConn, mainTable, seedNumbers: true);
            }

            using (var conn = new SQLiteConnection(toliConn))
            {
                conn.Open();
                string sql = $"SELECT * FROM {QuoteName(mainTable)}";
                DataTable dt = new DataTable();
                new SQLiteDataAdapter(sql, conn).Fill(dt);

                if (!string.IsNullOrWhiteSpace(keyword) && dt.Columns.Count > 0)
                {
                    string cEn = FindColumnName(dt, "en", "eng", "англи");
                    string cMn = FindColumnName(dt, "mn", "mon", "монгол");
                    string cRu = FindColumnName(dt, "ru", "rus", "орос");
                    string lang = cmbLang.Text;
                    string kw = keyword.Replace("'", "''");

                    if (lang == "Англи" && !string.IsNullOrWhiteSpace(cEn))
                        dt.DefaultView.RowFilter = $"[{cEn}] LIKE '%{kw}%'";
                    else if (lang == "Монгол" && !string.IsNullOrWhiteSpace(cMn))
                        dt.DefaultView.RowFilter = $"[{cMn}] LIKE '%{kw}%'";
                    else if (lang == "Орос" && !string.IsNullOrWhiteSpace(cRu))
                        dt.DefaultView.RowFilter = $"[{cRu}] LIKE '%{kw}%'";
                    else
                    {
                        var parts = new List<string>();
                        if (!string.IsNullOrWhiteSpace(cEn)) parts.Add($"[{cEn}] LIKE '%{kw}%'");
                        if (!string.IsNullOrWhiteSpace(cMn)) parts.Add($"[{cMn}] LIKE '%{kw}%'");
                        if (!string.IsNullOrWhiteSpace(cRu)) parts.Add($"[{cRu}] LIKE '%{kw}%'");
                        if (parts.Count > 0) dt.DefaultView.RowFilter = string.Join(" OR ", parts);
                    }
                }

                dgvMain.Columns.Clear();
                dgvMain.AutoGenerateColumns = true;
                dgvMain.DataSource = dt;
                HideIdColumn(dgvMain);
                StyleGrid(dgvMain);
            }
        }

        private void LoadSavedWords()
        {
            if (string.IsNullOrWhiteSpace(savedTable))
            {
                savedTable = "words";
                EnsureDefaultTable(savedConn, savedTable, seedNumbers: false);
            }

            using (var conn = new SQLiteConnection(savedConn))
            {
                conn.Open();
                string sql = $"SELECT * FROM {QuoteName(savedTable)}";
                DataTable dt = new DataTable();
                new SQLiteDataAdapter(sql, conn).Fill(dt);

                dgvSaved.Columns.Clear();
                dgvSaved.AutoGenerateColumns = true;
                dgvSaved.DataSource = dt;
                HideIdColumn(dgvSaved);
                StyleGrid(dgvSaved);
            }
        }

        private void PopulateInputsFromRow(DataGridViewRow row, DataTable dt)
        {
            if (row == null || dt == null) return;
            DataRowView drv = row.DataBoundItem as DataRowView;
            if (drv == null) return;

            string cEn = FindColumnName(dt, "en", "eng", "англи");
            string cMn = FindColumnName(dt, "mn", "mon", "монгол");
            string cRu = FindColumnName(dt, "ru", "rus", "орос");

            txtEn.Enabled = true;
            txtMn.Enabled = true;
            txtRu.Enabled = true;

            txtEn.Text = !string.IsNullOrWhiteSpace(cEn) ? drv[cEn]?.ToString() ?? "" : "";
            txtMn.Text = !string.IsNullOrWhiteSpace(cMn) ? drv[cMn]?.ToString() ?? "" : "";
            txtRu.Text = !string.IsNullOrWhiteSpace(cRu) ? drv[cRu]?.ToString() ?? "" : "";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadMainWords(txtSearch.Text.Trim());
        }

        private void cmbLang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadMainWords(txtSearch.Text.Trim());
        }

        private void dgvMain_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgvMain.DataSource is DataTable dt)) return;

            var row = dgvMain.Rows[e.RowIndex];
            DataRowView drv = row.DataBoundItem as DataRowView;
            if (drv == null) return;

            activeGrid = "main";
            selectedSavedId = -1;

            string cId = FindColumnName(dt, "id");
            selectedMainId = (!string.IsNullOrWhiteSpace(cId) && int.TryParse(drv[cId]?.ToString(), out int idVal)) ? idVal : -1;

            PopulateInputsFromRow(row, dt);
        }

        private void dgvSaved_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (!(dgvSaved.DataSource is DataTable dt)) return;

            var row = dgvSaved.Rows[e.RowIndex];
            DataRowView drv = row.DataBoundItem as DataRowView;
            if (drv == null) return;

            activeGrid = "saved";
            selectedMainId = -1;

            string cId = FindColumnName(dt, "id");
            selectedSavedId = (!string.IsNullOrWhiteSpace(cId) && int.TryParse(drv[cId]?.ToString(), out int idVal)) ? idVal : -1;

            PopulateInputsFromRow(row, dt);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(mainTable)) return;
            if (!(dgvMain.DataSource is DataTable dt)) return;

            string cEn = FindColumnName(dt, "en", "eng", "англи");
            string cMn = FindColumnName(dt, "mn", "mon", "монгол");
            string cRu = FindColumnName(dt, "ru", "rus", "орос");
            if (string.IsNullOrWhiteSpace(cEn) || string.IsNullOrWhiteSpace(cMn) || string.IsNullOrWhiteSpace(cRu)) return;

            if (string.IsNullOrWhiteSpace(txtEn.Text) && string.IsNullOrWhiteSpace(txtMn.Text) && string.IsNullOrWhiteSpace(txtRu.Text))
            {
                MessageBox.Show("3 хэлний аль нэг эсвэл бүх үгийг бичнэ үү.");
                return;
            }

            using (var conn = new SQLiteConnection(toliConn))
            {
                conn.Open();
                string sql = $"INSERT INTO {QuoteName(mainTable)} ({QuoteName(cEn)}, {QuoteName(cMn)}, {QuoteName(cRu)}) VALUES (@en, @mn, @ru)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@en", txtEn.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", txtMn.Text.Trim());
                    cmd.Parameters.AddWithValue("@ru", txtRu.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            ClearInputs();
            LoadMainWords(txtSearch.Text.Trim());
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedMainId == -1 || string.IsNullOrWhiteSpace(mainTable))
            {
                MessageBox.Show("Засах мөрөө зүүн хүснэгтээс сонгоно уу.");
                return;
            }
            if (!(dgvMain.DataSource is DataTable dt)) return;

            string idCol = FindColumnName(dt, "id");
            string cEn = FindColumnName(dt, "en", "eng", "англи");
            string cMn = FindColumnName(dt, "mn", "mon", "монгол");
            string cRu = FindColumnName(dt, "ru", "rus", "орос");
            if (string.IsNullOrWhiteSpace(idCol) || string.IsNullOrWhiteSpace(cEn) || string.IsNullOrWhiteSpace(cMn) || string.IsNullOrWhiteSpace(cRu)) return;

            using (var conn = new SQLiteConnection(toliConn))
            {
                conn.Open();
                string sql = $"UPDATE {QuoteName(mainTable)} SET {QuoteName(cEn)}=@en, {QuoteName(cMn)}=@mn, {QuoteName(cRu)}=@ru WHERE {QuoteName(idCol)}=@id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@en", txtEn.Text.Trim());
                    cmd.Parameters.AddWithValue("@mn", txtMn.Text.Trim());
                    cmd.Parameters.AddWithValue("@ru", txtRu.Text.Trim());
                    cmd.Parameters.AddWithValue("@id", selectedMainId);
                    cmd.ExecuteNonQuery();
                }
            }
            ClearInputs();
            LoadMainWords(txtSearch.Text.Trim());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (activeGrid == "saved" && selectedSavedId != -1 && !string.IsNullOrWhiteSpace(savedTable))
            {
                if (!(dgvSaved.DataSource is DataTable sdt)) return;
                string sIdCol = FindColumnName(sdt, "id");
                if (string.IsNullOrWhiteSpace(sIdCol)) return;

                using (var conn = new SQLiteConnection(savedConn))
                {
                    conn.Open();
                    string sql = $"DELETE FROM {QuoteName(savedTable)} WHERE {QuoteName(sIdCol)}=@id";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedSavedId);
                        cmd.ExecuteNonQuery();
                    }
                }
                ClearInputs();
                LoadSavedWords();
                return;
            }

            if (selectedMainId == -1 || string.IsNullOrWhiteSpace(mainTable))
            {
                MessageBox.Show("Устгах мөрөө хүснэгтээс сонгоно уу.");
                return;
            }
            if (!(dgvMain.DataSource is DataTable dt)) return;

            string idCol = FindColumnName(dt, "id");
            if (string.IsNullOrWhiteSpace(idCol)) return;

            using (var conn = new SQLiteConnection(toliConn))
            {
                conn.Open();
                string sql = $"DELETE FROM {QuoteName(mainTable)} WHERE {QuoteName(idCol)}=@id";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", selectedMainId);
                    cmd.ExecuteNonQuery();
                }
            }
            ClearInputs();
            LoadMainWords(txtSearch.Text.Trim());
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEn.Text) && string.IsNullOrWhiteSpace(txtMn.Text) && string.IsNullOrWhiteSpace(txtRu.Text))
            {
                MessageBox.Show("Санах үгээ сонгох эсвэл бичнэ үү.");
                return;
            }
            if (string.IsNullOrWhiteSpace(savedTable)) return;
            if (!(dgvSaved.DataSource is DataTable dt)) return;

            string cEn = FindColumnName(dt, "en", "eng", "англи");
            string cMn = FindColumnName(dt, "mn", "mon", "монгол");
            string cRu = FindColumnName(dt, "ru", "rus", "орос");
            string cDate = FindColumnName(dt, "saved_at", "_at", "date", "time", "огноо");

            using (var conn = new SQLiteConnection(savedConn))
            {
                conn.Open();
                var cols = new List<string>();
                var vals = new List<string>();

                if (!string.IsNullOrWhiteSpace(cEn)) { cols.Add(QuoteName(cEn)); vals.Add("@en"); }
                if (!string.IsNullOrWhiteSpace(cMn)) { cols.Add(QuoteName(cMn)); vals.Add("@mn"); }
                if (!string.IsNullOrWhiteSpace(cRu)) { cols.Add(QuoteName(cRu)); vals.Add("@ru"); }
                if (!string.IsNullOrWhiteSpace(cDate)) { cols.Add(QuoteName(cDate)); vals.Add("@saved_at"); }

                if (cols.Count == 0) return;

                string sql = $"INSERT INTO {QuoteName(savedTable)} ({string.Join(", ", cols)}) VALUES ({string.Join(", ", vals)})";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    if (sql.Contains("@en")) cmd.Parameters.AddWithValue("@en", txtEn.Text.Trim());
                    if (sql.Contains("@mn")) cmd.Parameters.AddWithValue("@mn", txtMn.Text.Trim());
                    if (sql.Contains("@ru")) cmd.Parameters.AddWithValue("@ru", txtRu.Text.Trim());
                    if (sql.Contains("@saved_at")) cmd.Parameters.AddWithValue("@saved_at", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
            LoadSavedWords();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtEn.Clear();
            txtMn.Clear();
            txtRu.Clear();
            selectedMainId = -1;
            selectedSavedId = -1;
            activeGrid = "main";
        }

        private void btnMyagmardorj_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Бүтээгч: Мягмардорж\nТөсөл: Толь бичиг\nКод: M.IT24D032", "Мэдээлэл");
        }
    }
}