using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SQLQueryParserValidator.Analysis;
using SQLQueryParserValidator.AST;
using SQLQueryParserValidator.Lexer;
using SQLQueryParserValidator.Models;

namespace SQLQueryParserValidator
{
    // Main window. The form only collects the query and displays the result
    // of each compiler phase; all analysis work is done by QueryAnalyzer.
    public partial class Form1 : Form
    {
        private readonly QueryAnalyzer analyzer;
        private bool isAnalyzing;
        private Label[] outputTitles;

        // The 7 phase boxes of the pipeline strip, built in code so their
        // color and text can change after every analysis.
        private readonly List<Panel> phasePanels = new List<Panel>();
        private readonly List<Label> phaseLabels = new List<Label>();

        private static readonly string[] PhaseNames =
        {
            "Lexical Analysis",
            "Syntax Analysis",
            "AST Generation",
            "Semantic Analysis",
            "Symbol Table",
            "IR Generation",
            "Validation"
        };

        public Form1()
        {
            InitializeComponent();
            analyzer = new QueryAnalyzer();
            outputTitles = new Label[]
            {
                lblOutTokens, lblOutParse, lblOutAst, lblOutSemantic,
                lblOutSymbol, lblOutIr, lblOutErrors
            };
            SetupListViews();
            BuildPhaseBoxes();
            ShowSymbolTable(analyzer.BuildSymbolEntries(null));
            treeParse.Nodes.Add("Parse tree will appear here in Phase 2 (Syntax Analysis).");
            treeAst.Nodes.Add("AST will appear here in Phase 3 (AST Generation).");
            txtSemantic.Text = "Semantic analysis report will appear here in Phase 4.";
            txtIr.Text = "Intermediate Representation will appear here in Phase 6.";
        }

        // ----- Setup -----

        private void SetupListViews()
        {
            lstTokens.Columns.Add("#", 30);
            lstTokens.Columns.Add("Token Type", 100);
            lstTokens.Columns.Add("Lexeme", 90);
            lstTokens.Columns.Add("Line", 42);
            lstTokens.Columns.Add("Column", 56);

            lstSymbol.Columns.Add("Table", 85);
            lstSymbol.Columns.Add("Column", 85);
            lstSymbol.Columns.Add("Data Type", 80);
            lstSymbol.Columns.Add("Status in Query", 130);

            lstErrors.Columns.Add("Error Type", 115);
            lstErrors.Columns.Add("Line", 45);
            lstErrors.Columns.Add("Column", 60);
            lstErrors.Columns.Add("Error Message", 420);
        }

        private void BuildPhaseBoxes()
        {
            for (int i = 0; i < PhaseNames.Length; i++)
            {
                Panel panel = new Panel();
                panel.Size = new Size(158, 84);
                panel.Margin = new Padding(4, 2, 4, 2);
                panel.BorderStyle = BorderStyle.FixedSingle;

                // One label for the whole box (phase name, status and
                // detail) so the lines can never overlap each other.
                Label label = new Label();
                label.Dock = DockStyle.Fill;
                label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                label.TextAlign = ContentAlignment.MiddleCenter;
                label.Padding = new Padding(2);

                panel.Controls.Add(label);
                flowPhases.Controls.Add(panel);

                phasePanels.Add(panel);
                phaseLabels.Add(label);
            }

            ResetPhaseBoxes();
        }

        private void ResetPhaseBoxes()
        {
            for (int i = 0; i < phasePanels.Count; i++)
            {
                SetPhaseBox(i, PhaseStatus.Ready, "Ready");
            }
        }

        private void SetPhaseBox(int index, PhaseStatus status, string detail)
        {
            Color backColor;
            Color foreColor;
            string statusText;

            if (status == PhaseStatus.Passed)
            {
                backColor = Color.FromArgb(217, 234, 211);
                foreColor = Color.FromArgb(20, 90, 40);
                statusText = "✓ Passed";
            }
            else if (status == PhaseStatus.Failed)
            {
                backColor = Color.FromArgb(244, 204, 204);
                foreColor = Color.FromArgb(140, 20, 20);
                statusText = "✗ Failed";
            }
            else if (status == PhaseStatus.Skipped)
            {
                backColor = Color.FromArgb(231, 230, 230);
                foreColor = Color.FromArgb(110, 110, 110);
                statusText = "○ Skipped";
            }
            else
            {
                backColor = Color.FromArgb(237, 240, 245);
                foreColor = Color.FromArgb(31, 56, 100);
                statusText = "● Ready";
            }

            phasePanels[index].BackColor = backColor;
            phaseLabels[index].ForeColor = foreColor;
            phaseLabels[index].Text = (index + 1) + ". " + PhaseNames[index] +
                "\n" + statusText + "\n" + detail;
        }

        // ----- Button handlers -----

        // Executes the 7 phases one by one, in order. Each phase first
        // shows "Executing", then its own output appears in its tab.
        // If a phase fails, the next work phases are Skipped and their
        // output is not generated; Phase 7 always runs last and shows
        // the generated error list with the final Invalid result.
        // If all phases pass, the final result is
        // Valid with the complete output of every phase.
        private async void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (isAnalyzing)
            {
                return;
            }

            isAnalyzing = true;
            btnAnalyze.Enabled = false;
            btnClear.Enabled = false;

            try
            {
                AnalysisResult result = analyzer.Analyze(txtQuery.Text);
                ResetOutputsForExecution();

                for (int i = 0; i < result.Phases.Count; i++)
                {
                    await ExecutePhaseStep(result, i);
                }

                ShowFinalStatus(result);
            }
            finally
            {
                btnAnalyze.Enabled = true;
                btnClear.Enabled = true;
                isAnalyzing = false;
            }
        }

        private async Task ExecutePhaseStep(AnalysisResult result, int index)
        {
            PhaseResult phase = result.Phases[index];

            if (phase.Status == PhaseStatus.Skipped)
            {
                SetPhaseBox(index, phase.Status, phase.Detail);
                SetOutputTitleState(index, "skipped");
                ShowSkippedOutput(index);
                await Task.Delay(300);
                return;
            }

            SetPhaseBoxExecuting(index);
            SetOutputTitleState(index, "executing");
            await Task.Delay(700);

            RevealPhaseOutput(result, index);
            SetPhaseBox(index, phase.Status, phase.Detail);
            SetOutputTitleState(index,
                phase.Status == PhaseStatus.Passed ? "passed" : "failed");
            await Task.Delay(400);
        }

        private void RevealPhaseOutput(AnalysisResult result, int index)
        {
            if (index == 0)
            {
                ShowTokens(result);
            }
            else if (index == 1)
            {
                ShowParseTree(result);
            }
            else if (index == 2)
            {
                ShowAst(result);
            }
            else if (index == 3)
            {
                ShowSemantic(result);
            }
            else if (index == 4)
            {
                ShowSymbolTable(result.SymbolEntries);
            }
            else if (index == 5)
            {
                ShowIr(result);
            }
            else
            {
                ShowErrors(result);
            }
        }

        private void ResetOutputsForExecution()
        {
            lstTokens.Items.Clear();
            treeParse.Nodes.Clear();
            treeParse.Nodes.Add("Waiting for Phase 2 (Syntax Analysis)...");
            treeAst.Nodes.Clear();
            treeAst.Nodes.Add("Waiting for Phase 3 (AST Generation)...");
            txtSemantic.Text = "Waiting for Phase 4 (Semantic Analysis)...";
            ShowSymbolTable(analyzer.BuildSymbolEntries(null));
            txtIr.Text = "Waiting for Phase 6 (IR Generation)...";
            lstErrors.Items.Clear();
            lblErrorSummary.Text = "Executing phases one by one...";
            lblErrorSummary.ForeColor = Color.FromArgb(31, 56, 100);
            ResetPhaseBoxes();
            ResetOutputTitles();
            pnlStatus.BackColor = Color.FromArgb(237, 160, 0);
            lblStatus.Text = "Executing...";
            lblStatus.ForeColor = Color.White;
        }

        private void ShowSkippedOutput(int index)
        {
            string message = "Not generated - the query became invalid " +
                             "in an earlier phase, so this phase was skipped.";

            if (index == 1)
            {
                treeParse.Nodes.Clear();
                treeParse.Nodes.Add(message);
            }
            else if (index == 2)
            {
                treeAst.Nodes.Clear();
                treeAst.Nodes.Add(message);
            }
            else if (index == 3)
            {
                txtSemantic.Text = message;
            }
            else if (index == 4)
            {
                lstSymbol.Items.Clear();
                ListViewItem item = new ListViewItem(message);
                item.ForeColor = Color.FromArgb(110, 110, 110);
                lstSymbol.Items.Add(item);
            }
            else if (index == 5)
            {
                txtIr.Text = message;
            }
            else if (index == 6)
            {
                lstErrors.Items.Clear();
                lblErrorSummary.Text = message;
                lblErrorSummary.ForeColor = Color.FromArgb(110, 110, 110);
            }
        }

        private void SetPhaseBoxExecuting(int index)
        {
            phasePanels[index].BackColor = Color.FromArgb(255, 242, 204);
            phaseLabels[index].ForeColor = Color.FromArgb(140, 100, 0);
            phaseLabels[index].Text = (index + 1) + ". " + PhaseNames[index] +
                "\n\u25B6 Executing...";
        }

        // Colours the title bar of a phase's own output panel, so it is
        // clear which table is being filled. Every panel stays visible;
        // no output ever disappears when the next phase runs.
        private void SetOutputTitleState(int index, string state)
        {
            if (state == "executing")
            {
                outputTitles[index].BackColor = Color.FromArgb(237, 160, 0);
            }
            else if (state == "passed")
            {
                outputTitles[index].BackColor = Color.FromArgb(34, 139, 34);
            }
            else if (state == "failed")
            {
                outputTitles[index].BackColor = Color.FromArgb(192, 0, 0);
            }
            else if (state == "skipped")
            {
                outputTitles[index].BackColor = Color.FromArgb(140, 140, 140);
            }
            else
            {
                outputTitles[index].BackColor = Color.FromArgb(31, 56, 100);
            }
        }

        private void ResetOutputTitles()
        {
            for (int i = 0; i < outputTitles.Length; i++)
            {
                SetOutputTitleState(i, "ready");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtQuery.Clear();
            lstTokens.Items.Clear();
            treeParse.Nodes.Clear();
            treeParse.Nodes.Add("Parse tree will appear here in Phase 2 (Syntax Analysis).");
            treeAst.Nodes.Clear();
            treeAst.Nodes.Add("AST will appear here in Phase 3 (AST Generation).");
            txtSemantic.Text = "Semantic analysis report will appear here in Phase 4.";
            ShowSymbolTable(analyzer.BuildSymbolEntries(null));
            txtIr.Clear();
            lstErrors.Items.Clear();
            lblErrorSummary.Text =
                "Errors will appear here with their type: Lexical, Syntax or Semantic.";
            lblErrorSummary.ForeColor = Color.FromArgb(31, 56, 100);
            ResetPhaseBoxes();
            ResetOutputTitles();
            pnlStatus.BackColor = Color.FromArgb(226, 232, 240);
            lblStatus.Text = "Ready";
            lblStatus.ForeColor = Color.FromArgb(31, 56, 100);
            txtQuery.Focus();
        }

        // ----- Display of each phase -----

        private void ShowFinalStatus(AnalysisResult result)
        {
            if (result.IsValid)
            {
                pnlStatus.BackColor = Color.FromArgb(34, 139, 34);
                lblStatus.Text = "✓ Valid Query";
                lblStatus.ForeColor = Color.White;
            }
            else
            {
                pnlStatus.BackColor = Color.FromArgb(192, 0, 0);
                lblStatus.Text = "✗ Invalid Query";
                lblStatus.ForeColor = Color.White;
            }
        }

        private void ShowTokens(AnalysisResult result)
        {
            lstTokens.Items.Clear();
            int number = 1;

            foreach (Token token in result.Tokens)
            {
                if (token.Type == TokenType.EndOfInput)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem(number.ToString());
                item.SubItems.Add(token.Type.ToString());
                item.SubItems.Add(token.Lexeme);
                item.SubItems.Add(token.Line.ToString());
                item.SubItems.Add(token.Column.ToString());
                item.ForeColor = TokenColor(token.Type);

                if (token.Type == TokenType.Keyword)
                {
                    item.Font = new Font("Consolas", 10.5F, FontStyle.Bold);
                }

                lstTokens.Items.Add(item);
                number++;
            }

            foreach (AnalysisError error in result.Errors)
            {
                if (error.Category != "Lexical")
                {
                    continue;
                }

                ListViewItem errorItem = new ListViewItem("!");
                errorItem.SubItems.Add("Lexical Error");
                errorItem.SubItems.Add(error.Message);
                errorItem.SubItems.Add(error.Line.ToString());
                errorItem.SubItems.Add(error.Column.ToString());
                errorItem.ForeColor = Color.FromArgb(192, 0, 0);
                errorItem.BackColor = Color.FromArgb(244, 204, 204);
                errorItem.ToolTipText = error.Message;
                lstTokens.Items.Add(errorItem);
            }
        }

        private Color TokenColor(TokenType type)
        {
            if (type == TokenType.Keyword)
            {
                return Color.FromArgb(31, 56, 100);
            }

            if (type == TokenType.NumberLiteral)
            {
                return Color.FromArgb(112, 48, 160);
            }

            if (type == TokenType.StringLiteral)
            {
                return Color.FromArgb(0, 128, 0);
            }

            if (type == TokenType.Operator)
            {
                return Color.FromArgb(192, 80, 0);
            }

            if (type == TokenType.Punctuation)
            {
                return Color.FromArgb(110, 110, 110);
            }

            return Color.Black;
        }

        private void ShowParseTree(AnalysisResult result)
        {
            treeParse.Nodes.Clear();

            if (result.ParseTree == null)
            {
                treeParse.Nodes.Add("Parse tree could not be created because " +
                                    "the query has a syntax error.");
                return;
            }

            treeParse.Nodes.Add(BuildTreeNode(result.ParseTree));
            treeParse.ExpandAll();
            if (treeParse.Nodes.Count > 0)
            {
                treeParse.TopNode = treeParse.Nodes[0];
            }
        }

        private void ShowSemantic(AnalysisResult result)
        {
            txtSemantic.Text = string.IsNullOrEmpty(result.SemanticReport)
                ? "Semantic analysis was not performed."
                : result.SemanticReport;
        }

        private void ShowAst(AnalysisResult result)
        {
            treeAst.Nodes.Clear();

            if (result.Ast == null)
            {
                treeAst.Nodes.Add(
                    "AST is generated in Phase 3, after successful syntax analysis.");
                return;
            }

            treeAst.Nodes.Add(BuildTreeNode(result.Ast));
            treeAst.ExpandAll();
            if (treeAst.Nodes.Count > 0)
            {
                treeAst.TopNode = treeAst.Nodes[0];
            }
        }

        private TreeNode BuildTreeNode(AstNode astNode)
        {
            TreeNode treeNode = new TreeNode(astNode.Label);
            foreach (AstNode child in astNode.Children)
            {
                treeNode.Nodes.Add(BuildTreeNode(child));
            }

            return treeNode;
        }

        private void ShowSymbolTable(List<SymbolTableEntry> entries)
        {
            lstSymbol.Items.Clear();

            foreach (SymbolTableEntry entry in entries)
            {
                ListViewItem item = new ListViewItem(entry.TableName);
                item.SubItems.Add(entry.ColumnName);
                item.SubItems.Add(entry.DataType);
                item.SubItems.Add(entry.Status);

                if (entry.Status == "Referenced in query")
                {
                    item.BackColor = Color.FromArgb(217, 234, 211);
                    item.ForeColor = Color.FromArgb(20, 90, 40);
                }
                else if (entry.Status == "Table referenced")
                {
                    item.BackColor = Color.FromArgb(255, 242, 204);
                }
                else if (entry.Status.StartsWith("NOT FOUND"))
                {
                    item.BackColor = Color.FromArgb(244, 204, 204);
                    item.ForeColor = Color.FromArgb(140, 20, 20);
                    item.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
                }

                lstSymbol.Items.Add(item);
            }
        }

        private void ShowIr(AnalysisResult result)
        {
            if (result.IsValid)
            {
                txtIr.Text = result.Ir;
            }
            else
            {
                txtIr.Text = "Intermediate Representation (Phase 6) is generated " +
                             "only for a successfully analyzed (valid) query.";
            }
        }

        private void ShowErrors(AnalysisResult result)
        {
            lstErrors.Items.Clear();

            int lexicalCount = 0;
            int syntaxCount = 0;
            int semanticCount = 0;

            foreach (AnalysisError error in result.Errors)
            {
                if (error.Category == "Lexical")
                {
                    lexicalCount++;
                }
                else if (error.Category == "Syntax")
                {
                    syntaxCount++;
                }
                else if (error.Category == "Semantic")
                {
                    semanticCount++;
                }

                ListViewItem item = new ListViewItem(error.Category + " Error");
                item.SubItems.Add(error.Line > 0 ? error.Line.ToString() : "-");
                item.SubItems.Add(error.Column > 0 ? error.Column.ToString() : "-");
                item.SubItems.Add(error.Message);
                item.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

                if (error.Category == "Lexical")
                {
                    item.ForeColor = Color.FromArgb(112, 48, 160);
                    item.BackColor = Color.FromArgb(234, 224, 245);
                }
                else if (error.Category == "Syntax")
                {
                    item.ForeColor = Color.FromArgb(192, 0, 0);
                    item.BackColor = Color.FromArgb(252, 228, 228);
                }
                else
                {
                    item.ForeColor = Color.FromArgb(191, 90, 0);
                    item.BackColor = Color.FromArgb(255, 238, 214);
                }

                lstErrors.Items.Add(item);
            }

            if (result.Errors.Count == 0)
            {
                lblErrorSummary.Text = "✓ No errors found. The query passed lexical, " +
                                       "syntax and semantic analysis.";
                lblErrorSummary.ForeColor = Color.FromArgb(20, 90, 40);
            }
            else
            {
                lblErrorSummary.Text = "✗ " + result.Errors.Count + " error(s) found" +
                    "  —  Lexical: " + lexicalCount +
                    "  |  Syntax: " + syntaxCount +
                    "  |  Semantic: " + semanticCount;
                lblErrorSummary.ForeColor = Color.FromArgb(192, 0, 0);
            }
        }
    }
}
