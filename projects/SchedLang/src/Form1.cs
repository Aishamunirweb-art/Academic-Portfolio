using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SchedLang
{
    public partial class Form1 : Form
    {
        private Checker lastResult;
        private bool lastHasErrors = true;

        private const string SampleProgram =
@"/* Fall 2026 timetable - BS Computer Science */

teacher Ali   ""Dr. Ali Khan""     max 9;
teacher Sara  ""Ms. Sara Ahmed""   max 9;
teacher Bilal ""Mr. Bilal Hassan"" max 6;

room R1   capacity 50;
room R2   capacity 50;
room Lab1 capacity 40;

section BCS5A size 45;
section BCS5B size 38;

course CC ""Compiler Construction"" credit 3 teacher Ali;
course DB ""Database Systems"" credit 3 teacher Sara;
course AI ""Artificial Intelligence"" credit 3 teacher Bilal;

schedule BCS5A {
    mon 08:30 - 10:00 : CC in R1;
    wed 08:30 - 10:00 : CC in R1;
    mon 10:00 - 11:30 : DB in R2;
    thu 10:00 - 11:30 : DB in R2;
    tue 11:30 - 13:00 : AI in R1;
    fri 11:30 - 13:00 : AI in R1;
}

schedule BCS5B {
    tue 08:30 - 10:00 : CC in R2;
    thu 08:30 - 10:00 : CC in R2;
    mon 11:30 - 13:00 : DB in Lab1;
    wed 11:30 - 13:00 : DB in Lab1;
    tue 14:00 - 15:30 : AI in R1;
    thu 14:00 - 15:30 : AI in R1;
}";

        private const string ErrorProgram =
@"// This program has mistakes on purpose
teacher Ali ""Dr. Ali Khan"" max 3;
room R1 capacity 30;
room R1 capacity 60;
section BCS5A size 45;
course CC ""Compiler Construction"" credit 3 teacher Ali;
course OS ""Operating Systems"" credit 3 teacher Zain;

schedule BCS5A {
    mon 09:00 - 10:30 : CC in R1;
    mon 10:00 - 11:00 : CC in R1;
    tue 11:00 - 10:00 : CC in R1;
    thu 09:00 - 10:30 : ML in R1;
    fri 09:00 10:30 : CC in R1;
    sat 9:5 - 10:00 : CC in R1 @;
}";

        public Form1()
        {
            InitializeComponent();
            SetupGrid(dgvTokens, "Line:10", "Col:10", "Category:20", "Type:20", "Lexeme:40");
            SetupGrid(dgvSymbols, "Name:18", "Kind:15", "Details:55", "Line:10");
            SetupGrid(dgvLoad, "Teacher:35", "Classes:15", "Hours/week:15", "Limit:15", "Status:20");
            SetupGrid(dgvMessages, "Type:8", "Phase:9", "Line:5", "Message:78");
            SetupGrid(dgvTests, "#:4", "Phase:9", "Test:30", "Expected:25", "Actual:40", "Result:7");
            this.Shown += (s, e) => DrawTimetable();          // redraw once the window has its final size
            this.ResizeEnd += (s, e) => DrawTimetable();
            this.SizeChanged += (s, e) => DrawTimetable();
            tabMain.SelectedIndexChanged += (s, e) => { if (tabMain.SelectedTab == tabTimetable) DrawTimetable(); };
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtCode.Text = SampleProgram.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            Compile();
            txtCode.Select(0, 0);
            ActiveControl = btnCompile;
        }

        private void btnCompile_Click(object sender, EventArgs e) { Compile(); }

        private void btnSample_Click(object sender, EventArgs e)
        {
            txtCode.Text = SampleProgram.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            Compile();
        }

        private void btnErrorDemo_Click(object sender, EventArgs e)
        {
            txtCode.Text = ErrorProgram.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
            Compile();
            tabMain.SelectedTab = tabTimetable;
        }

        // ---------------- the four compiler phases ----------------
        private void Compile()
        {
            // Phase 1: lexical analysis
            var lexer = new Lexer(txtCode.Text);
            var tokens = lexer.Tokenize();
            dgvTokens.Rows.Clear();
            foreach (var t in tokens)
                dgvTokens.Rows.Add(t.Line, t.Column, t.Category, t.Type.ToString(), t.Lexeme);

            // Phase 2: syntax analysis
            var parser = new Parser(tokens);
            var tree = parser.ParseProgram();
            txtTree.Text = TreePrinter.Print(tree).Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

            // Phase 3: semantic analysis (symbol table, clash detection)
            var checker = new Checker();
            checker.Check(tree);

            dgvSymbols.Rows.Clear();
            foreach (var s in checker.Symbols.Entries)
                dgvSymbols.Rows.Add(s.Name, s.Kind, s.Details, s.Line);

            dgvLoad.Rows.Clear();
            foreach (var l in checker.Loads)
            {
                bool over = l.MaxHours > 0 && l.Hours > l.MaxHours;
                int row = dgvLoad.Rows.Add(l.FullName, l.Classes, l.Hours, l.MaxHours > 0 ? l.MaxHours.ToString() : "-", over ? "Over limit" : "OK");
                if (over) dgvLoad.Rows[row].DefaultCellStyle.ForeColor = Color.DarkOrange;
            }

            // Messages from every phase, sorted by line
            var errors = lexer.Errors.Concat(parser.Errors).Concat(checker.Errors).OrderBy(m => m.Line).ToList();
            var warnings = checker.Warnings.OrderBy(m => m.Line).ToList();
            dgvMessages.Rows.Clear();
            foreach (var m in errors.Concat(warnings))
            {
                int row = dgvMessages.Rows.Add(m.IsWarning ? "Warning" : "Error", m.Phase, m.Line, m.Message);
                dgvMessages.Rows[row].DefaultCellStyle.ForeColor = m.IsWarning ? Color.DarkOrange : Color.Firebrick;
            }

            lastResult = checker;
            lastHasErrors = errors.Count > 0;

            if (lastHasErrors)
            {
                lblStatus.ForeColor = Color.Firebrick;
                lblStatus.Text = "✖ Compilation failed: " + errors.Count + " error(s), " + warnings.Count + " warning(s). Double-click a message to jump to its line.";
            }
            else
            {
                lblStatus.ForeColor = Color.SeaGreen;
                lblStatus.Text = "✔ Compiled successfully: " + checker.Classes.Count + " classes, " +
                                 checker.Classes.Select(c => c.Section).Distinct().Count() + " section(s), 0 errors, " + warnings.Count + " warning(s).";
            }
            btnExport.Enabled = !lastHasErrors && checker.Classes.Count > 0;

            // Section picker for the timetable view
            string previous = cboSection.SelectedItem as string;
            cboSection.Items.Clear();
            foreach (var s in checker.Symbols.Entries.Where(s => s.Kind == "section")) cboSection.Items.Add(s.Name);
            if (cboSection.Items.Count > 0)
                cboSection.SelectedItem = (previous != null && cboSection.Items.Contains(previous)) ? previous : cboSection.Items[0];
            DrawTimetable();
            txtCode.SelectionLength = 0;
        }

        private void DrawTimetable()
        {
            if (lastResult == null || picTimetable.ClientSize.Width < 50 || picTimetable.ClientSize.Height < 50) return;
            string section = cboSection.SelectedItem as string;
            var classes = lastResult.Classes.Where(c => c.Section == section).ToList();
            var old = picTimetable.Image;
            picTimetable.Image = TimetableRenderer.Draw(classes, picTimetable.ClientSize.Width, picTimetable.ClientSize.Height);
            if (old != null) old.Dispose();
        }

        private void cboSection_SelectedIndexChanged(object sender, EventArgs e) { DrawTimetable(); }

        // redraw when the window is resized or maximized
        private void picTimetable_SizeChanged(object sender, EventArgs e)
        {
            if (picTimetable.ClientSize.Width > 50 && picTimetable.ClientSize.Height > 50) DrawTimetable();
        }

        // Phase 4: code generation (HTML timetable)
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (lastResult == null || lastHasErrors) return;
            using (var dlg = new SaveFileDialog { Filter = "Web page (*.html)|*.html", FileName = "timetable.html" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                File.WriteAllText(dlg.FileName, HtmlGenerator.Generate(lastResult.Classes, lastResult.Loads, "Class Timetable"));
                try { Process.Start(new ProcessStartInfo(dlg.FileName) { UseShellExecute = true }); }
                catch { MessageBox.Show("Saved to " + dlg.FileName, "SchedLang"); }
            }
        }

        // Runs the automated test suite (TestSuite.cs) and shows each result
        private void btnRunTests_Click(object sender, EventArgs e)
        {
            var results = TestSuite.RunAll();
            dgvTests.Rows.Clear();
            foreach (var r in results)
            {
                int row = dgvTests.Rows.Add(r.Number, r.Phase, r.Name, r.Expected, r.Actual, r.Passed ? "PASS" : "FAIL");
                var cell = dgvTests.Rows[row].Cells[5];
                cell.Style.ForeColor = Color.White;
                cell.Style.BackColor = r.Passed ? Color.SeaGreen : Color.Firebrick;
                cell.Style.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            }
            int passed = results.Count(r => r.Passed);
            lblTestSummary.ForeColor = passed == results.Count ? Color.SeaGreen : Color.Firebrick;
            lblTestSummary.Text = passed + " of " + results.Count + " tests passed  (Lexical " +
                results.Count(r => r.Phase == "Lexical") + ", Syntax " + results.Count(r => r.Phase == "Syntax") +
                ", Semantic " + results.Count(r => r.Phase == "Semantic") + ", Code gen " + results.Count(r => r.Phase == "Code gen") + ")";
        }

        // Double-click an error to jump to that line in the code
        private void dgvMessages_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int line = Convert.ToInt32(dgvMessages.Rows[e.RowIndex].Cells[2].Value) - 1;
            if (line < 0 || line >= txtCode.Lines.Length) return;
            int start = txtCode.GetFirstCharIndexFromLine(line);
            txtCode.Focus();
            txtCode.Select(start, txtCode.Lines[line].Length);
            txtCode.ScrollToCaret();
        }

        // Ctrl+Enter compiles
        private void txtCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Enter) { Compile(); e.SuppressKeyPress = true; }
        }

        private static void SetupGrid(DataGridView grid, params string[] columns)
        {
            grid.Columns.Clear();
            foreach (var c in columns)
            {
                var parts = c.Split(':');
                int col = grid.Columns.Add("col" + parts[0].Replace("/", ""), parts[0]);
                grid.Columns[col].FillWeight = float.Parse(parts[1]);
                grid.Columns[col].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 28;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
        }
    }
}
