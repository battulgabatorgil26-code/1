using Microsoft.Data.Sqlite;

namespace tolibicig
{
    public partial class Form1 : Form
    {
        private readonly string toliPath = Path.Combine(AppContext.BaseDirectory, "toli.db");
        private readonly string savedPath = Path.Combine(AppContext.BaseDirectory, "saved.db");

        private TextBox tSearch, tEng, tMon, tRus;
        private ComboBox cLang;
        private DataGridView gWords, gSaved;
        private Button bAdd, bEdit, bDel, bClear, bSave;
        private ToolStripItem lStatus;
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
            FindControlsAndWire();
            InitDatabases();
            LoadWords();
            LoadSaved();
        }

        // ===== Control-uudiig avtomataar olj holboh =====
        private static List<Control> GetAll(Control root)
        {
            var list = new List<Control>();
            foreach (Control c in root.Controls)
            {
                list.Add(c);
                list.AddRange(GetAll(c));
            }
            return list;
        }

        private static Point ScreenPos(Control c)
        {
            return c.Parent != null ? c.Parent.PointToScreen(c.Location) : c.Location;
        }

        private Button FindButton(List<Control> all, string text)
        {
            return all.OfType<Button>().FirstOrDefault(b => b.Text.Contains(text));
        }

        private void FindControlsAndWire()
        {
            var all = GetAll(this);

            var grids = all.OfType<DataGridView>().OrderBy(g => ScreenPos(g).X).ToList();
            gWords = grids[0];
            gSaved = grids.Count > 1 ? grids[1] : null;

            var boxes = all.OfType<TextBox>().OrderBy(t => ScreenPos(t).Y).ToList();
            tSearch = boxes[0];
            var bottom = boxes.Skip(1).OrderBy(t => ScreenPos(t).X).ToList();
            tEng = bottom[0];
            tMon = bottom[1];
            tRus = bottom[2];

            cLang = all.OfType<ComboBox>().FirstOrDefault();

            bAdd = FindButton(all, "Нэмэх");
            bEdit = FindButton(all, "Засах");
            bDel = FindButton(all, "Устгах");
            bClear = FindButton(all, "Цэвэрлэх");
            bSave = FindButton(all, "Санах");

            var strip = all.OfType<StatusStrip>().FirstOrDefault();
            if (strip != null) lStatus = strip.Items.OfType<ToolStripStatusLabel>().FirstOrDefault();

            gWords.AllowUserToAddRows = false;
            gWords.AllowUserToDeleteRows = false;
            gWords.ReadOnly = true;
            gWords.MultiSelect = false;
            gWords.RowHeadersVisible = false;
            gWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            while (gWords.Columns.Count < 4) gWords.Columns.Add("c" + gWords.Columns.Count, "");
            gWords.Columns[0].HeaderText = "№";
            gWords.Columns[1].HeaderText = "Англи";
            gWords.Columns[2].HeaderText = "Монгол";
            gWords.Columns[3].HeaderText = "Орос";
            gWords.Columns[0].FillWeight = 30;

            if (gSaved != null)
            {
                gSaved.AllowUserToAddRows = false;
                gSaved.ReadOnly = true;
                gSaved.RowHeadersVisible = false;
                gSaved.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                gSaved.BackgroundColor = Color.White;
                gSaved.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                if (gSaved.Columns.Count == 0) gSaved.Columns.Add("colSaved", "Санасан үг");
            }

            if (cLang != null)
            {
                if (cLang.Items.Count == 0)
                    cLang.Items.AddRange(new object[] { "Бүгд", "Англи", "Монгол", "Орос" });
                cLang.DropDownStyle = ComboBoxStyle.DropDownList;
                if (cLang.SelectedIndex < 0) cLang.SelectedIndex = 0;
                cLang.SelectedIndexChanged += (s, e) => LoadWords();
            }

            tSearch.TextChanged += (s, e) => LoadWords();
            gWords.SelectionChanged += GWords_SelectionChanged;

            if (bAdd != null) bAdd.Click += BtnAdd_Click;
            if (bEdit != null) bEdit.Click += BtnEdit_Click;
            if (bDel != null) bDel.Click += BtnDelete_Click;
            if (bClear != null) bClear.Click += BtnClear_Click;
            if (bSave != null) bSave.Click += BtnSave_Click;
        }

        // ===== DATABASE =====
        private void InitDatabases()
        {
            using (var con = new SqliteConnection($"Data Source={toliPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS words (
                    id INTEGER PRIMARY KEY AUTOINCREMENT,
                    eng TEXT NOT NULL, mon TEXT NOT NULL, rus TEXT NOT NULL);";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT COUNT(*) FROM words;";
                if ((long)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = @"INSERT INTO words (eng, mon, rus) VALUES
                        ('one','нэг','один'),('two','хоёр','два'),('three','гурав','три'),
                        ('four','дөрөв','четыре'),('five','тав','пять'),('six','зургаа','шесть'),
                        ('seven','долоо','семь'),('eight','найм','восемь'),
                        ('nine','ес','девять'),('ten','арав','десять');";
                    cmd.ExecuteNonQuery();
                }
            }

            using (var con = new SqliteConnection($"Data Source={savedPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = @"CREATE TABLE IF NOT EXISTS saved_words (
                    id INTEGER PRIMARY KEY,
                    eng TEXT NOT NULL, mon TEXT NOT NULL, rus TEXT NOT NULL,
                    saved_at TEXT DEFAULT CURRENT_TIMESTAMP);";
                cmd.ExecuteNonQuery();
            }
        }

        private void LoadWords()
        {
            if (gWords == null || tSearch == null) return;
            string q = tSearch.Text.Trim();
            string where = "";
            if (q != "")
            {
                switch (cLang?.SelectedItem?.ToString())
                {
                    case "Англи": where = "WHERE eng LIKE @q"; break;
                    case "Монгол": where = "WHERE mon LIKE @q"; break;
                    case "Орос": where = "WHERE rus LIKE @q"; break;
                    default: where = "WHERE eng LIKE @q OR mon LIKE @q OR rus LIKE @q"; break;
                }
            }

            gWords.Rows.Clear();
            using (var con = new SqliteConnection($"Data Source={toliPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = $"SELECT id, eng, mon, rus FROM words {where} ORDER BY id;";
                if (q != "") cmd.Parameters.AddWithValue("@q", "%" + q + "%");
                using (var r = cmd.ExecuteReader())
                {
                    int no = 1;
                    while (r.Read())
                    {
                        int idx = gWords.Rows.Add(no++, r.GetString(1), r.GetString(2), r.GetString(3));
                        gWords.Rows[idx].Tag = r.GetInt32(0);
                    }
                }
            }
            gWords.ClearSelection();
            selectedId = -1;
            UpdateStatus();
        }

        private void LoadSaved()
        {
            if (gSaved == null) return;
            gSaved.Rows.Clear();
            using (var con = new SqliteConnection($"Data Source={savedPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT eng, rus, mon FROM saved_words ORDER BY saved_at DESC;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        gSaved.Rows.Add($"{r.GetString(0)} - {r.GetString(1)} - {r.GetString(2)}");
                }
            }
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            string text = $"Нийт: {gWords.Rows.Count} үг · Санасан: {(gSaved?.Rows.Count ?? 0)}";

            if (lStatus != null)
                lStatus.Text = text;

            foreach (Control c in GetAll(this))
            {
                if (c is Label lbl && lbl.Text.StartsWith("Нийт"))
                    lbl.Text = text;
            }
        }

        // ===== TOVCHNUUD =====
        private void GWords_SelectionChanged(object sender, EventArgs e)
        {
            if (gWords.SelectedRows.Count == 0) { selectedId = -1; return; }
            var row = gWords.SelectedRows[0];
            if (row.Tag == null) return;
            selectedId = (int)row.Tag;
            tEng.Text = row.Cells[1].Value?.ToString();
            tMon.Text = row.Cells[2].Value?.ToString();
            tRus.Text = row.Cells[3].Value?.ToString();
        }

        private bool InputOk()
        {
            if (string.IsNullOrWhiteSpace(tEng.Text) ||
                string.IsNullOrWhiteSpace(tMon.Text) ||
                string.IsNullOrWhiteSpace(tRus.Text))
            {
                MessageBox.Show("Гурван хэлний үгийг бүгдийг нь бөглөнө үү!");
                return false;
            }
            return true;
        }

        private void ClearInputs()
        {
            tEng.Clear(); tMon.Clear(); tRus.Clear();
            selectedId = -1;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!InputOk()) return;
            using (var con = new SqliteConnection($"Data Source={toliPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT INTO words (eng, mon, rus) VALUES (@e, @m, @r);";
                cmd.Parameters.AddWithValue("@e", tEng.Text.Trim());
                cmd.Parameters.AddWithValue("@m", tMon.Text.Trim());
                cmd.Parameters.AddWithValue("@r", tRus.Text.Trim());
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId < 0) { MessageBox.Show("Засах мөрөө сонгоно уу!"); return; }
            if (!InputOk()) return;
            using (var con = new SqliteConnection($"Data Source={toliPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "UPDATE words SET eng=@e, mon=@m, rus=@r WHERE id=@id;";
                cmd.Parameters.AddWithValue("@e", tEng.Text.Trim());
                cmd.Parameters.AddWithValue("@m", tMon.Text.Trim());
                cmd.Parameters.AddWithValue("@r", tRus.Text.Trim());
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId < 0) { MessageBox.Show("Устгах мөрөө сонгоно уу!"); return; }
            if (MessageBox.Show("Энэ үгийг устгах уу?", "Баталгаажуулах",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            using (var con = new SqliteConnection($"Data Source={toliPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "DELETE FROM words WHERE id=@id;";
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.ExecuteNonQuery();
            }
            ClearInputs();
            LoadWords();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
            tSearch.Clear();
            if (cLang != null) cLang.SelectedIndex = 0;
            LoadWords();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (selectedId < 0) { MessageBox.Show("Санах мөрөө сонгоно уу!"); return; }
            using (var con = new SqliteConnection($"Data Source={savedPath}"))
            {
                con.Open();
                var cmd = con.CreateCommand();
                cmd.CommandText = "INSERT OR IGNORE INTO saved_words (id, eng, mon, rus) VALUES (@id,@e,@m,@r);";
                cmd.Parameters.AddWithValue("@id", selectedId);
                cmd.Parameters.AddWithValue("@e", tEng.Text.Trim());
                cmd.Parameters.AddWithValue("@m", tMon.Text.Trim());
                cmd.Parameters.AddWithValue("@r", tRus.Text.Trim());
                cmd.ExecuteNonQuery();
            }
            LoadSaved();
        }

        // ===== Designer-iin huuchin function-uud (ustgahgui) =====
        private void Form1_Load(object sender, EventArgs e) { }
        private void Form1_ClientSizeChanged(object sender, EventArgs e) { }
        private void jj(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e) { }
        private void button5_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void toolStripStatusLabel1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }

        private void button6_Click(object sender, EventArgs e)
        {
            string info =
            "Толь бичиг\n" +
            "Хувилбар: 1.0.0.0\n\n" +
            "Англи – Орос – Монгол толь бичиг.\n\n" +
            "Оюутны код: M.IT24D040\n" +
            "Оюутан: Б.Бат-Оргил\n" +
            "Copyright © 2026";

            MessageBox.Show(
                info,
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
