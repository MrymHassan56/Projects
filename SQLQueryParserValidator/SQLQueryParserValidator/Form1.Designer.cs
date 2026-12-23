using System.Drawing;
using System.Windows.Forms;

namespace SQLQueryParserValidator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Panel();
            this.lblTitle = new Label();
            this.pnlQueryCard = new Panel();
            this.lblQueryTitle = new Label();
            this.txtQuery = new TextBox();
            this.btnAnalyze = new Button();
            this.btnClear = new Button();
            this.pnlStatus = new Panel();
            this.lblStatus = new Label();
            this.pnlPhasesCard = new Panel();
            this.lblPhasesTitle = new Label();
            this.flowPhases = new FlowLayoutPanel();
            this.tblOutputs = new TableLayoutPanel();
            this.lblErrorSummary = new Label();
            this.pnlOutTokens = new Panel();
            this.lblOutTokens = new Label();
            this.lstTokens = new ListView();
            this.pnlOutParse = new Panel();
            this.lblOutParse = new Label();
            this.treeParse = new TreeView();
            this.pnlOutAst = new Panel();
            this.lblOutAst = new Label();
            this.treeAst = new TreeView();
            this.pnlOutSemantic = new Panel();
            this.lblOutSemantic = new Label();
            this.txtSemantic = new TextBox();
            this.pnlOutSymbol = new Panel();
            this.lblOutSymbol = new Label();
            this.lstSymbol = new ListView();
            this.pnlOutIr = new Panel();
            this.lblOutIr = new Label();
            this.txtIr = new TextBox();
            this.pnlOutErrors = new Panel();
            this.lblOutErrors = new Label();
            this.lstErrors = new ListView();
            this.colTokenType = new ColumnHeader();
            this.colLexeme = new ColumnHeader();
            this.colTokenLine = new ColumnHeader();
            this.colTokenColumn = new ColumnHeader();
            this.colSymbolTable = new ColumnHeader();
            this.colSymbolColumn = new ColumnHeader();
            this.colSymbolType = new ColumnHeader();
            this.colSymbolStatus = new ColumnHeader();
            this.colErrorType = new ColumnHeader();
            this.colErrorLine = new ColumnHeader();
            this.colErrorColumn = new ColumnHeader();
            this.colErrorMessage = new ColumnHeader();
            this.pnlHeader.SuspendLayout();
            this.pnlQueryCard.SuspendLayout();
            this.pnlStatus.SuspendLayout();
            this.pnlPhasesCard.SuspendLayout();
            this.tblOutputs.SuspendLayout();
            this.pnlOutTokens.SuspendLayout();
            this.pnlOutParse.SuspendLayout();
            this.pnlOutAst.SuspendLayout();
            this.pnlOutSemantic.SuspendLayout();
            this.pnlOutSymbol.SuspendLayout();
            this.pnlOutIr.SuspendLayout();
            this.pnlOutErrors.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = Color.FromArgb(31, 56, 100);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Location = new Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new Size(1240, 50);
            this.pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(24, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(430, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "SQL Query Parser and Validator";
            //
            // pnlQueryCard
            //
            this.pnlQueryCard.BackColor = Color.White;
            this.pnlQueryCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlQueryCard.Controls.Add(this.txtQuery);
            this.pnlQueryCard.Controls.Add(this.lblQueryTitle);
            this.pnlQueryCard.Location = new Point(24, 58);
            this.pnlQueryCard.Name = "pnlQueryCard";
            this.pnlQueryCard.Size = new Size(400, 112);
            this.pnlQueryCard.TabIndex = 1;
            //
            // lblQueryTitle
            //
            this.lblQueryTitle.AutoSize = true;
            this.lblQueryTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblQueryTitle.ForeColor = Color.FromArgb(31, 56, 100);
            this.lblQueryTitle.Location = new Point(14, 10);
            this.lblQueryTitle.Name = "lblQueryTitle";
            this.lblQueryTitle.Size = new Size(90, 21);
            this.lblQueryTitle.TabIndex = 0;
            this.lblQueryTitle.Text = "SQL Query";
            //
            // txtQuery
            //
            this.txtQuery.BackColor = Color.FromArgb(247, 249, 252);
            this.txtQuery.BorderStyle = BorderStyle.FixedSingle;
            this.txtQuery.Font = new Font("Consolas", 12F);
            this.txtQuery.Location = new Point(14, 38);
            this.txtQuery.Multiline = true;
            this.txtQuery.Name = "txtQuery";
            this.txtQuery.ScrollBars = ScrollBars.Vertical;
            this.txtQuery.Size = new Size(372, 62);
            this.txtQuery.TabIndex = 1;
            this.txtQuery.Text = "SELECT name, age FROM Students WHERE age >= 18 ORDER BY age DESC;";
            //
            // btnAnalyze
            //
            this.btnAnalyze.BackColor = Color.FromArgb(0, 128, 128);
            this.btnAnalyze.FlatStyle = FlatStyle.Flat;
            this.btnAnalyze.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnAnalyze.ForeColor = Color.White;
            this.btnAnalyze.Location = new Point(24, 178);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new Size(194, 40);
            this.btnAnalyze.TabIndex = 2;
            this.btnAnalyze.Text = "Analyze Query";
            this.btnAnalyze.UseVisualStyleBackColor = false;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            //
            // btnClear
            //
            this.btnClear.BackColor = Color.White;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.Font = new Font("Segoe UI", 12F);
            this.btnClear.ForeColor = Color.FromArgb(31, 56, 100);
            this.btnClear.Location = new Point(230, 178);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new Size(194, 40);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear / Reset";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // pnlStatus
            //
            this.pnlStatus.BackColor = Color.FromArgb(110, 110, 110);
            this.pnlStatus.Controls.Add(this.lblStatus);
            this.pnlStatus.Location = new Point(24, 226);
            this.pnlStatus.Name = "pnlStatus";
            this.pnlStatus.Size = new Size(400, 42);
            this.pnlStatus.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Dock = DockStyle.Fill;
            this.lblStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.White;
            this.lblStatus.Location = new Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(400, 42);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Ready";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            //
            // pnlPhasesCard
            //
            this.pnlPhasesCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            this.pnlPhasesCard.BackColor = Color.White;
            this.pnlPhasesCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlPhasesCard.Controls.Add(this.flowPhases);
            this.pnlPhasesCard.Controls.Add(this.lblPhasesTitle);
            this.pnlPhasesCard.Location = new Point(440, 58);
            this.pnlPhasesCard.Name = "pnlPhasesCard";
            this.pnlPhasesCard.Size = new Size(776, 210);
            this.pnlPhasesCard.TabIndex = 5;
            //
            // lblPhasesTitle
            //
            this.lblPhasesTitle.AutoSize = true;
            this.lblPhasesTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.lblPhasesTitle.ForeColor = Color.FromArgb(31, 56, 100);
            this.lblPhasesTitle.Location = new Point(14, 10);
            this.lblPhasesTitle.Name = "lblPhasesTitle";
            this.lblPhasesTitle.Size = new Size(320, 21);
            this.lblPhasesTitle.TabIndex = 0;
            this.lblPhasesTitle.Text = "Compiler Phases Execution (7 Phases)";
            //
            // flowPhases
            //
            this.flowPhases.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.flowPhases.Location = new Point(14, 40);
            this.flowPhases.Name = "flowPhases";
            this.flowPhases.Size = new Size(748, 156);
            this.flowPhases.TabIndex = 1;
            this.flowPhases.WrapContents = true;
            //
            // tblOutputs
            //
            this.tblOutputs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            this.tblOutputs.ColumnCount = 4;
            this.tblOutputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tblOutputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tblOutputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tblOutputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tblOutputs.Controls.Add(this.pnlOutTokens, 0, 0);
            this.tblOutputs.Controls.Add(this.pnlOutParse, 1, 0);
            this.tblOutputs.Controls.Add(this.pnlOutAst, 2, 0);
            this.tblOutputs.Controls.Add(this.pnlOutSemantic, 3, 0);
            this.tblOutputs.Controls.Add(this.pnlOutSymbol, 0, 1);
            this.tblOutputs.Controls.Add(this.pnlOutIr, 1, 1);
            this.tblOutputs.Controls.Add(this.pnlOutErrors, 2, 1);
            this.tblOutputs.Location = new Point(24, 276);
            this.tblOutputs.Name = "tblOutputs";
            this.tblOutputs.RowCount = 2;
            this.tblOutputs.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            this.tblOutputs.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            this.tblOutputs.SetColumnSpan(this.pnlOutErrors, 2);
            this.tblOutputs.Size = new Size(1192, 432);
            this.tblOutputs.TabIndex = 6;
            //
            // pnlOutTokens
            //
            this.pnlOutTokens.BackColor = Color.White;
            this.pnlOutTokens.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutTokens.Controls.Add(this.lstTokens);
            this.pnlOutTokens.Controls.Add(this.lblOutTokens);
            this.pnlOutTokens.Dock = DockStyle.Fill;
            this.pnlOutTokens.Margin = new Padding(4);
            this.pnlOutTokens.Name = "pnlOutTokens";
            this.pnlOutTokens.TabIndex = 0;
            //
            // lblOutTokens
            //
            this.lblOutTokens.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutTokens.Dock = DockStyle.Top;
            this.lblOutTokens.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutTokens.ForeColor = Color.White;
            this.lblOutTokens.Name = "lblOutTokens";
            this.lblOutTokens.Padding = new Padding(8, 5, 0, 5);
            this.lblOutTokens.Size = new Size(290, 30);
            this.lblOutTokens.TabIndex = 0;
            this.lblOutTokens.Text = "Phase 1 Output - Lexemes / Tokens";
            //
            // lstTokens
            //
            this.lstTokens.BorderStyle = BorderStyle.None;
            this.lstTokens.Dock = DockStyle.Fill;
            this.lstTokens.Font = new Font("Segoe UI", 10F);
            this.lstTokens.FullRowSelect = true;
            this.lstTokens.GridLines = true;
            this.lstTokens.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.lstTokens.Name = "lstTokens";
            this.lstTokens.ShowItemToolTips = true;
            this.lstTokens.TabIndex = 1;
            this.lstTokens.UseCompatibleStateImageBehavior = false;
            this.lstTokens.View = View.Details;
            //
            // colTokenType
            //
            this.colTokenType.Text = "Token Type";
            this.colTokenType.Width = 92;
            //
            // colLexeme
            //
            this.colLexeme.Text = "Lexeme";
            this.colLexeme.Width = 82;
            //
            // colTokenLine
            //
            this.colTokenLine.Text = "Line";
            this.colTokenLine.Width = 40;
            //
            // colTokenColumn
            //
            this.colTokenColumn.Text = "Column";
            this.colTokenColumn.Width = 54;
            //
            // pnlOutParse
            //
            this.pnlOutParse.BackColor = Color.White;
            this.pnlOutParse.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutParse.Controls.Add(this.treeParse);
            this.pnlOutParse.Controls.Add(this.lblOutParse);
            this.pnlOutParse.Dock = DockStyle.Fill;
            this.pnlOutParse.Margin = new Padding(4);
            this.pnlOutParse.Name = "pnlOutParse";
            this.pnlOutParse.TabIndex = 1;
            //
            // lblOutParse
            //
            this.lblOutParse.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutParse.Dock = DockStyle.Top;
            this.lblOutParse.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutParse.ForeColor = Color.White;
            this.lblOutParse.Name = "lblOutParse";
            this.lblOutParse.Padding = new Padding(8, 5, 0, 5);
            this.lblOutParse.Size = new Size(290, 30);
            this.lblOutParse.TabIndex = 0;
            this.lblOutParse.Text = "Phase 2 Output - Syntax / Parse Tree";
            //
            // treeParse
            //
            this.treeParse.BorderStyle = BorderStyle.None;
            this.treeParse.Dock = DockStyle.Fill;
            this.treeParse.Font = new Font("Segoe UI", 10.5F);
            this.treeParse.Name = "treeParse";
            this.treeParse.TabIndex = 1;
            //
            // pnlOutAst
            //
            this.pnlOutAst.BackColor = Color.White;
            this.pnlOutAst.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutAst.Controls.Add(this.treeAst);
            this.pnlOutAst.Controls.Add(this.lblOutAst);
            this.pnlOutAst.Dock = DockStyle.Fill;
            this.pnlOutAst.Margin = new Padding(4);
            this.pnlOutAst.Name = "pnlOutAst";
            this.pnlOutAst.TabIndex = 2;
            //
            // lblOutAst
            //
            this.lblOutAst.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutAst.Dock = DockStyle.Top;
            this.lblOutAst.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutAst.ForeColor = Color.White;
            this.lblOutAst.Name = "lblOutAst";
            this.lblOutAst.Padding = new Padding(8, 5, 0, 5);
            this.lblOutAst.Size = new Size(290, 30);
            this.lblOutAst.TabIndex = 0;
            this.lblOutAst.Text = "Phase 3 Output - AST";
            //
            // treeAst
            //
            this.treeAst.BorderStyle = BorderStyle.None;
            this.treeAst.Dock = DockStyle.Fill;
            this.treeAst.Font = new Font("Segoe UI", 10.5F);
            this.treeAst.Name = "treeAst";
            this.treeAst.TabIndex = 1;
            //
            // pnlOutSemantic
            //
            this.pnlOutSemantic.BackColor = Color.White;
            this.pnlOutSemantic.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutSemantic.Controls.Add(this.txtSemantic);
            this.pnlOutSemantic.Controls.Add(this.lblOutSemantic);
            this.pnlOutSemantic.Dock = DockStyle.Fill;
            this.pnlOutSemantic.Margin = new Padding(4);
            this.pnlOutSemantic.Name = "pnlOutSemantic";
            this.pnlOutSemantic.TabIndex = 3;
            //
            // lblOutSemantic
            //
            this.lblOutSemantic.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutSemantic.Dock = DockStyle.Top;
            this.lblOutSemantic.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutSemantic.ForeColor = Color.White;
            this.lblOutSemantic.Name = "lblOutSemantic";
            this.lblOutSemantic.Padding = new Padding(8, 5, 0, 5);
            this.lblOutSemantic.Size = new Size(290, 30);
            this.lblOutSemantic.TabIndex = 0;
            this.lblOutSemantic.Text = "Phase 4 Output - Semantic Report";
            //
            // txtSemantic
            //
            this.txtSemantic.BackColor = Color.FromArgb(247, 249, 252);
            this.txtSemantic.BorderStyle = BorderStyle.None;
            this.txtSemantic.Dock = DockStyle.Fill;
            this.txtSemantic.Font = new Font("Consolas", 10.5F);
            this.txtSemantic.Multiline = true;
            this.txtSemantic.Name = "txtSemantic";
            this.txtSemantic.ReadOnly = true;
            this.txtSemantic.ScrollBars = ScrollBars.Vertical;
            this.txtSemantic.TabIndex = 1;
            this.txtSemantic.WordWrap = true;
            //
            // pnlOutSymbol
            //
            this.pnlOutSymbol.BackColor = Color.White;
            this.pnlOutSymbol.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutSymbol.Controls.Add(this.lstSymbol);
            this.pnlOutSymbol.Controls.Add(this.lblOutSymbol);
            this.pnlOutSymbol.Dock = DockStyle.Fill;
            this.pnlOutSymbol.Margin = new Padding(4);
            this.pnlOutSymbol.Name = "pnlOutSymbol";
            this.pnlOutSymbol.TabIndex = 4;
            //
            // lblOutSymbol
            //
            this.lblOutSymbol.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutSymbol.Dock = DockStyle.Top;
            this.lblOutSymbol.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutSymbol.ForeColor = Color.White;
            this.lblOutSymbol.Name = "lblOutSymbol";
            this.lblOutSymbol.Padding = new Padding(8, 5, 0, 5);
            this.lblOutSymbol.Size = new Size(290, 30);
            this.lblOutSymbol.TabIndex = 0;
            this.lblOutSymbol.Text = "Phase 5 Output - Symbol Table";
            //
            // lstSymbol
            //
            this.lstSymbol.BorderStyle = BorderStyle.None;
            this.lstSymbol.Dock = DockStyle.Fill;
            this.lstSymbol.Font = new Font("Segoe UI", 10F);
            this.lstSymbol.FullRowSelect = true;
            this.lstSymbol.GridLines = true;
            this.lstSymbol.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.lstSymbol.Name = "lstSymbol";
            this.lstSymbol.ShowItemToolTips = true;
            this.lstSymbol.TabIndex = 1;
            this.lstSymbol.UseCompatibleStateImageBehavior = false;
            this.lstSymbol.View = View.Details;
            //
            // colSymbolTable
            //
            this.colSymbolTable.Text = "Table";
            this.colSymbolTable.Width = 80;
            //
            // colSymbolColumn
            //
            this.colSymbolColumn.Text = "Column";
            this.colSymbolColumn.Width = 80;
            //
            // colSymbolType
            //
            this.colSymbolType.Text = "Type";
            this.colSymbolType.Width = 64;
            //
            // colSymbolStatus
            //
            this.colSymbolStatus.Text = "Status";
            this.colSymbolStatus.Width = 72;
            //
            // pnlOutIr
            //
            this.pnlOutIr.BackColor = Color.White;
            this.pnlOutIr.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutIr.Controls.Add(this.txtIr);
            this.pnlOutIr.Controls.Add(this.lblOutIr);
            this.pnlOutIr.Dock = DockStyle.Fill;
            this.pnlOutIr.Margin = new Padding(4);
            this.pnlOutIr.Name = "pnlOutIr";
            this.pnlOutIr.TabIndex = 5;
            //
            // lblOutIr
            //
            this.lblOutIr.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutIr.Dock = DockStyle.Top;
            this.lblOutIr.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutIr.ForeColor = Color.White;
            this.lblOutIr.Name = "lblOutIr";
            this.lblOutIr.Padding = new Padding(8, 5, 0, 5);
            this.lblOutIr.Size = new Size(290, 30);
            this.lblOutIr.TabIndex = 0;
            this.lblOutIr.Text = "Phase 6 Output - IR";
            //
            // txtIr
            //
            this.txtIr.BackColor = Color.FromArgb(247, 249, 252);
            this.txtIr.BorderStyle = BorderStyle.None;
            this.txtIr.Dock = DockStyle.Fill;
            this.txtIr.Font = new Font("Consolas", 10.5F);
            this.txtIr.Multiline = true;
            this.txtIr.Name = "txtIr";
            this.txtIr.ReadOnly = true;
            this.txtIr.ScrollBars = ScrollBars.Vertical;
            this.txtIr.TabIndex = 1;
            this.txtIr.WordWrap = true;
            //
            // pnlOutErrors
            //
            this.pnlOutErrors.BackColor = Color.White;
            this.pnlOutErrors.BorderStyle = BorderStyle.FixedSingle;
            this.pnlOutErrors.Controls.Add(this.lstErrors);
            this.pnlOutErrors.Controls.Add(this.lblErrorSummary);
            this.pnlOutErrors.Controls.Add(this.lblOutErrors);
            this.pnlOutErrors.Dock = DockStyle.Fill;
            this.pnlOutErrors.Margin = new Padding(4);
            this.pnlOutErrors.Name = "pnlOutErrors";
            this.pnlOutErrors.TabIndex = 6;
            //
            // lblOutErrors
            //
            this.lblOutErrors.BackColor = Color.FromArgb(31, 56, 100);
            this.lblOutErrors.Dock = DockStyle.Top;
            this.lblOutErrors.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblOutErrors.ForeColor = Color.White;
            this.lblOutErrors.Name = "lblOutErrors";
            this.lblOutErrors.Padding = new Padding(8, 5, 0, 5);
            this.lblOutErrors.Size = new Size(290, 30);
            this.lblOutErrors.TabIndex = 0;
            this.lblOutErrors.Text = "Phase 7 Output - Validation / Errors";
            //
            // lstErrors
            //
            this.lstErrors.BorderStyle = BorderStyle.None;
            this.lstErrors.Dock = DockStyle.Fill;
            this.lstErrors.Font = new Font("Segoe UI", 10F);
            this.lstErrors.FullRowSelect = true;
            this.lstErrors.GridLines = true;
            this.lstErrors.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.lstErrors.Name = "lstErrors";
            this.lstErrors.ShowItemToolTips = true;
            this.lstErrors.TabIndex = 1;
            this.lstErrors.UseCompatibleStateImageBehavior = false;
            this.lstErrors.View = View.Details;
            //
            // colErrorType
            //
            this.colErrorType.Text = "Error Type";
            this.colErrorType.Width = 110;
            //
            // colErrorLine
            //
            this.colErrorLine.Text = "Line";
            this.colErrorLine.Width = 45;
            //
            // colErrorColumn
            //
            this.colErrorColumn.Text = "Column";
            this.colErrorColumn.Width = 60;
            //
            // colErrorMessage
            //
            this.colErrorMessage.Text = "Error Message";
            this.colErrorMessage.Width = 360;
            //
            // lblErrorSummary
            //
            this.lblErrorSummary.Dock = DockStyle.Top;
            this.lblErrorSummary.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblErrorSummary.ForeColor = Color.FromArgb(31, 56, 100);
            this.lblErrorSummary.Name = "lblErrorSummary";
            this.lblErrorSummary.Padding = new Padding(8, 4, 0, 4);
            this.lblErrorSummary.Size = new Size(590, 28);
            this.lblErrorSummary.TabIndex = 1;
            this.lblErrorSummary.Text = "Errors will appear here.";
            //
            // Form1
            //
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(238, 242, 247);
            this.ClientSize = new Size(1240, 720);
            this.Controls.Add(this.tblOutputs);
            this.Controls.Add(this.pnlPhasesCard);
            this.Controls.Add(this.pnlStatus);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnAnalyze);
            this.Controls.Add(this.pnlQueryCard);
            this.Controls.Add(this.pnlHeader);
            this.MinimumSize = new Size(1100, 640);
            this.Name = "Form1";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "SQL Query Parser and Validator";
            this.WindowState = FormWindowState.Maximized;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlQueryCard.ResumeLayout(false);
            this.pnlQueryCard.PerformLayout();
            this.pnlStatus.ResumeLayout(false);
            this.pnlPhasesCard.ResumeLayout(false);
            this.pnlPhasesCard.PerformLayout();
            this.tblOutputs.ResumeLayout(false);
            this.pnlOutTokens.ResumeLayout(false);
            this.pnlOutTokens.PerformLayout();
            this.pnlOutParse.ResumeLayout(false);
            this.pnlOutParse.PerformLayout();
            this.pnlOutAst.ResumeLayout(false);
            this.pnlOutAst.PerformLayout();
            this.pnlOutSemantic.ResumeLayout(false);
            this.pnlOutSemantic.PerformLayout();
            this.pnlOutSymbol.ResumeLayout(false);
            this.pnlOutSymbol.PerformLayout();
            this.pnlOutIr.ResumeLayout(false);
            this.pnlOutIr.PerformLayout();
            this.pnlOutErrors.ResumeLayout(false);
            this.pnlOutErrors.PerformLayout();
            this.ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlQueryCard;
        private Label lblQueryTitle;
        private TextBox txtQuery;
        private Button btnAnalyze;
        private Button btnClear;
        private Panel pnlStatus;
        private Label lblStatus;
        private Panel pnlPhasesCard;
        private Label lblPhasesTitle;
        private FlowLayoutPanel flowPhases;
        private TableLayoutPanel tblOutputs;
        private Label lblErrorSummary;
        private Panel pnlOutTokens;
        private Label lblOutTokens;
        private ListView lstTokens;
        private Panel pnlOutParse;
        private Label lblOutParse;
        private TreeView treeParse;
        private Panel pnlOutAst;
        private Label lblOutAst;
        private TreeView treeAst;
        private Panel pnlOutSemantic;
        private Label lblOutSemantic;
        private TextBox txtSemantic;
        private Panel pnlOutSymbol;
        private Label lblOutSymbol;
        private ListView lstSymbol;
        private Panel pnlOutIr;
        private Label lblOutIr;
        private TextBox txtIr;
        private Panel pnlOutErrors;
        private Label lblOutErrors;
        private ListView lstErrors;
        private ColumnHeader colTokenType;
        private ColumnHeader colLexeme;
        private ColumnHeader colTokenLine;
        private ColumnHeader colTokenColumn;
        private ColumnHeader colSymbolTable;
        private ColumnHeader colSymbolColumn;
        private ColumnHeader colSymbolType;
        private ColumnHeader colSymbolStatus;
        private ColumnHeader colErrorType;
        private ColumnHeader colErrorLine;
        private ColumnHeader colErrorColumn;
        private ColumnHeader colErrorMessage;
    }
}
