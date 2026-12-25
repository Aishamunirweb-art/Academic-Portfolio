namespace SchedLang
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.btnCompile = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnSample = new System.Windows.Forms.Button();
            this.btnErrorDemo = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabTimetable = new System.Windows.Forms.TabPage();
            this.tabTokens = new System.Windows.Forms.TabPage();
            this.tabTree = new System.Windows.Forms.TabPage();
            this.tabSymbols = new System.Windows.Forms.TabPage();
            this.tabLoad = new System.Windows.Forms.TabPage();
            this.tabTests = new System.Windows.Forms.TabPage();
            this.picTimetable = new System.Windows.Forms.PictureBox();
            this.pnlSectionBar = new System.Windows.Forms.Panel();
            this.lblSection = new System.Windows.Forms.Label();
            this.cboSection = new System.Windows.Forms.ComboBox();
            this.dgvTokens = new System.Windows.Forms.DataGridView();
            this.txtTree = new System.Windows.Forms.TextBox();
            this.dgvSymbols = new System.Windows.Forms.DataGridView();
            this.dgvLoad = new System.Windows.Forms.DataGridView();
            this.dgvTests = new System.Windows.Forms.DataGridView();
            this.pnlTestBar = new System.Windows.Forms.Panel();
            this.btnRunTests = new System.Windows.Forms.Button();
            this.lblTestSummary = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dgvMessages = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.picTimetable)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSymbols)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMessages)).BeginInit();
            this.SuspendLayout();
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblTitle.Location = new System.Drawing.Point(10, 6);
            this.lblTitle.Text = "SchedLang  ·  Timetable Compiler";
            this.lblTitle.Name = "lblTitle";
            // lblCode
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(12, 48);
            this.lblCode.Text = "Source code (.sl)    Ctrl+Enter to compile";
            this.lblCode.Name = "lblCode";
            // txtCode
            this.txtCode.Font = new System.Drawing.Font("Consolas", 10.5F);
            this.txtCode.Multiline = true;
            this.txtCode.AcceptsTab = true;
            this.txtCode.WordWrap = false;
            this.txtCode.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtCode.Location = new System.Drawing.Point(12, 68);
            this.txtCode.Size = new System.Drawing.Size(380, 342);
            this.txtCode.TabIndex = 0;
            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left));
            this.txtCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCode_KeyDown);
            this.txtCode.Name = "txtCode";
            // btnCompile
            this.btnCompile.Location = new System.Drawing.Point(12, 418);
            this.btnCompile.Size = new System.Drawing.Size(90, 36);
            this.btnCompile.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnCompile.Text = "▶ Compile";
            this.btnCompile.UseVisualStyleBackColor = true;
            this.btnCompile.Click += new System.EventHandler(this.btnCompile_Click);
            this.btnCompile.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCompile.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.btnCompile.ForeColor = System.Drawing.Color.White;
            this.btnCompile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompile.UseVisualStyleBackColor = false;
            this.btnCompile.Name = "btnCompile";
            // btnExport
            this.btnExport.Location = new System.Drawing.Point(106, 418);
            this.btnExport.Size = new System.Drawing.Size(90, 36);
            this.btnExport.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnExport.Text = "Export HTML";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnExport.Name = "btnExport";
            // btnSample
            this.btnSample.Location = new System.Drawing.Point(200, 418);
            this.btnSample.Size = new System.Drawing.Size(92, 36);
            this.btnSample.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnSample.Text = "Sample";
            this.btnSample.UseVisualStyleBackColor = true;
            this.btnSample.Click += new System.EventHandler(this.btnSample_Click);
            this.btnSample.Name = "btnSample";
            // btnErrorDemo
            this.btnErrorDemo.Location = new System.Drawing.Point(296, 418);
            this.btnErrorDemo.Size = new System.Drawing.Size(96, 36);
            this.btnErrorDemo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.btnErrorDemo.Text = "Error demo";
            this.btnErrorDemo.UseVisualStyleBackColor = true;
            this.btnErrorDemo.Click += new System.EventHandler(this.btnErrorDemo_Click);
            this.btnErrorDemo.Name = "btnErrorDemo";
            // tabMain
            this.tabMain.Location = new System.Drawing.Point(405, 44);
            this.tabMain.Size = new System.Drawing.Size(843, 416);
            this.tabMain.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.tabMain.Name = "tabMain";
            // tabTimetable
            this.tabTimetable.Text = "Timetable";
            this.tabTimetable.UseVisualStyleBackColor = true;
            this.tabTimetable.Padding = new System.Windows.Forms.Padding(3);
            this.tabTimetable.Name = "tabTimetable";
            // tabTokens
            this.tabTokens.Text = "Tokens";
            this.tabTokens.UseVisualStyleBackColor = true;
            this.tabTokens.Padding = new System.Windows.Forms.Padding(3);
            this.tabTokens.Name = "tabTokens";
            // tabTree
            this.tabTree.Text = "Syntax tree";
            this.tabTree.UseVisualStyleBackColor = true;
            this.tabTree.Padding = new System.Windows.Forms.Padding(3);
            this.tabTree.Name = "tabTree";
            // tabSymbols
            this.tabSymbols.Text = "Symbol table";
            this.tabSymbols.UseVisualStyleBackColor = true;
            this.tabSymbols.Padding = new System.Windows.Forms.Padding(3);
            this.tabSymbols.Name = "tabSymbols";
            // tabLoad
            this.tabLoad.Text = "Teacher load";
            this.tabLoad.UseVisualStyleBackColor = true;
            this.tabLoad.Padding = new System.Windows.Forms.Padding(3);
            this.tabLoad.Name = "tabLoad";
            // tabTests
            this.tabTests.Text = "Tests";
            this.tabTests.UseVisualStyleBackColor = true;
            this.tabTests.Padding = new System.Windows.Forms.Padding(3);
            this.tabTests.Name = "tabTests";
            // picTimetable
            this.picTimetable.BackColor = System.Drawing.Color.White;
            this.picTimetable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picTimetable.SizeChanged += new System.EventHandler(this.picTimetable_SizeChanged);
            this.picTimetable.Name = "picTimetable";
            // pnlSectionBar
            this.pnlSectionBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSectionBar.Size = new System.Drawing.Size(100, 34);
            this.pnlSectionBar.Name = "pnlSectionBar";
            // lblSection
            this.lblSection.AutoSize = true;
            this.lblSection.Location = new System.Drawing.Point(4, 9);
            this.lblSection.Text = "Section:";
            this.lblSection.Name = "lblSection";
            // cboSection
            this.cboSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSection.Location = new System.Drawing.Point(64, 5);
            this.cboSection.Size = new System.Drawing.Size(180, 23);
            this.cboSection.SelectedIndexChanged += new System.EventHandler(this.cboSection_SelectedIndexChanged);
            this.cboSection.Name = "cboSection";
            // dgvTokens
            this.dgvTokens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTokens.Name = "dgvTokens";
            // txtTree
            this.txtTree.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtTree.Multiline = true;
            this.txtTree.ReadOnly = true;
            this.txtTree.WordWrap = false;
            this.txtTree.BackColor = System.Drawing.Color.White;
            this.txtTree.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTree.Name = "txtTree";
            // dgvSymbols
            this.dgvSymbols.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSymbols.Name = "dgvSymbols";
            // dgvLoad
            this.dgvLoad.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoad.Name = "dgvLoad";
            // dgvTests
            this.dgvTests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTests.Name = "dgvTests";
            // pnlTestBar
            this.pnlTestBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTestBar.Size = new System.Drawing.Size(100, 40);
            this.pnlTestBar.Name = "pnlTestBar";
            // btnRunTests
            this.btnRunTests.Location = new System.Drawing.Point(4, 5);
            this.btnRunTests.Size = new System.Drawing.Size(130, 30);
            this.btnRunTests.Text = "Run all tests";
            this.btnRunTests.UseVisualStyleBackColor = true;
            this.btnRunTests.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunTests.Click += new System.EventHandler(this.btnRunTests_Click);
            this.btnRunTests.Name = "btnRunTests";
            // lblTestSummary
            this.lblTestSummary.AutoSize = true;
            this.lblTestSummary.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTestSummary.Location = new System.Drawing.Point(146, 11);
            this.lblTestSummary.Text = "Click Run all tests to check every compiler phase.";
            this.lblTestSummary.Name = "lblTestSummary";
            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(12, 462);
            this.lblStatus.Text = "Ready";
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left));
            this.lblStatus.Name = "lblStatus";
            // dgvMessages
            this.dgvMessages.Location = new System.Drawing.Point(12, 484);
            this.dgvMessages.Size = new System.Drawing.Size(1236, 166);
            this.dgvMessages.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right));
            this.dgvMessages.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMessages_CellDoubleClick);
            this.dgvMessages.Name = "dgvMessages";
            this.tabMain.Controls.Add(this.tabTimetable);
            this.tabMain.Controls.Add(this.tabTokens);
            this.tabMain.Controls.Add(this.tabTree);
            this.tabMain.Controls.Add(this.tabSymbols);
            this.tabMain.Controls.Add(this.tabLoad);
            this.tabMain.Controls.Add(this.tabTests);
            this.tabTimetable.Controls.Add(this.picTimetable);
            this.tabTimetable.Controls.Add(this.pnlSectionBar);
            this.pnlSectionBar.Controls.Add(this.lblSection);
            this.pnlSectionBar.Controls.Add(this.cboSection);
            this.tabTokens.Controls.Add(this.dgvTokens);
            this.tabTree.Controls.Add(this.txtTree);
            this.tabSymbols.Controls.Add(this.dgvSymbols);
            this.tabLoad.Controls.Add(this.dgvLoad);
            this.tabTests.Controls.Add(this.dgvTests);
            this.tabTests.Controls.Add(this.pnlTestBar);
            this.pnlTestBar.Controls.Add(this.btnRunTests);
            this.pnlTestBar.Controls.Add(this.lblTestSummary);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
            this.ClientSize = new System.Drawing.Size(1260, 660);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SchedLang Compiler";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCode);
            this.Controls.Add(this.btnCompile);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnSample);
            this.Controls.Add(this.btnErrorDemo);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvMessages);
            ((System.ComponentModel.ISupportInitialize)(this.picTimetable)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTokens)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSymbols)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMessages)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Button btnCompile;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnSample;
        private System.Windows.Forms.Button btnErrorDemo;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabTimetable;
        private System.Windows.Forms.TabPage tabTokens;
        private System.Windows.Forms.TabPage tabTree;
        private System.Windows.Forms.TabPage tabSymbols;
        private System.Windows.Forms.TabPage tabLoad;
        private System.Windows.Forms.TabPage tabTests;
        private System.Windows.Forms.PictureBox picTimetable;
        private System.Windows.Forms.Panel pnlSectionBar;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.ComboBox cboSection;
        private System.Windows.Forms.DataGridView dgvTokens;
        private System.Windows.Forms.TextBox txtTree;
        private System.Windows.Forms.DataGridView dgvSymbols;
        private System.Windows.Forms.DataGridView dgvLoad;
        private System.Windows.Forms.DataGridView dgvTests;
        private System.Windows.Forms.Panel pnlTestBar;
        private System.Windows.Forms.Button btnRunTests;
        private System.Windows.Forms.Label lblTestSummary;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridView dgvMessages;
    }
}
