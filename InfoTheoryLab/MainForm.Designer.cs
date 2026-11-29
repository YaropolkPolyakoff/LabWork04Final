// MainForm.Designer.cs — автоматически генерируемый файл разметки формы.
// Лабораторная работа: «Потери при передаче информации по зашумлённому каналу связи», Вариант 70.
namespace InfoTheoryLab
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // ── Declarations ───────────────────────────────────────────────
            this.statusStrip            = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel   = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl             = new System.Windows.Forms.TabControl();

            // Tab 1
            this.tabNoiseless           = new System.Windows.Forms.TabPage();
            this.grpMessageInput        = new System.Windows.Forms.GroupBox();
            this.txtMessage             = new System.Windows.Forms.TextBox();
            this.btnAnalyzeMsg          = new System.Windows.Forms.Button();
            this.grpAlphabet            = new System.Windows.Forms.GroupBox();
            this.dgvAlphabet            = new System.Windows.Forms.DataGridView();
            this.colSymbol              = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFrequency           = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProbability         = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpNoiselessResult     = new System.Windows.Forms.GroupBox();
            this.btnCalcNoiseless       = new System.Windows.Forms.Button();
            this.btnClear               = new System.Windows.Forms.Button();
            this.tableLayoutResults     = new System.Windows.Forms.TableLayoutPanel();
            this.lblMsgLength           = new System.Windows.Forms.Label();
            this.lblMsgLengthVal        = new System.Windows.Forms.Label();
            this.lblAlphabetSize        = new System.Windows.Forms.Label();
            this.lblAlphabetSizeVal     = new System.Windows.Forms.Label();
            this.lblSumProb             = new System.Windows.Forms.Label();
            this.lblSumProbVal          = new System.Windows.Forms.Label();
            this.lblEntropy             = new System.Windows.Forms.Label();
            this.lblEntropyVal          = new System.Windows.Forms.Label();
            this.lblTotalInfo           = new System.Windows.Forms.Label();
            this.lblTotalInfoVal        = new System.Windows.Forms.Label();

            // Tab 2
            this.tabNoisy               = new System.Windows.Forms.TabPage();
            this.grpMatrixControl       = new System.Windows.Forms.GroupBox();
            this.lblAlphabetSizeN       = new System.Windows.Forms.Label();
            this.numAlphabetSize        = new System.Windows.Forms.NumericUpDown();
            this.btnGenerateMatrix      = new System.Windows.Forms.Button();
            this.btnCalcNoisy           = new System.Windows.Forms.Button();
            this.btnSyncAlphabet        = new System.Windows.Forms.Button();
            this.lblSyncHint            = new System.Windows.Forms.Label();
            this.grpChannelMatrix       = new System.Windows.Forms.GroupBox();
            this.dgvChannelMatrix       = new System.Windows.Forms.DataGridView();
            this.grpNoisyResult         = new System.Windows.Forms.GroupBox();
            this.tableLayoutNoisy       = new System.Windows.Forms.TableLayoutPanel();
            this.lblMatrixSum           = new System.Windows.Forms.Label();
            this.lblMatrixSumVal        = new System.Windows.Forms.Label();
            this.lblMaxEntropy          = new System.Windows.Forms.Label();
            this.lblMaxEntropyVal       = new System.Windows.Forms.Label();
            this.lblSourceEntropy       = new System.Windows.Forms.Label();
            this.lblSourceEntropyVal    = new System.Windows.Forms.Label();
            this.lblUnderload           = new System.Windows.Forms.Label();
            this.lblUnderloadVal        = new System.Windows.Forms.Label();
            this.lblSourceProbsCaption  = new System.Windows.Forms.Label();
            this.lstSourceProbs         = new System.Windows.Forms.ListBox();

            // ── Begin Init ─────────────────────────────────────────────────
            this.statusStrip.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabNoiseless.SuspendLayout();
            this.grpMessageInput.SuspendLayout();
            this.grpAlphabet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlphabet)).BeginInit();
            this.grpNoiselessResult.SuspendLayout();
            this.tableLayoutResults.SuspendLayout();
            this.tabNoisy.SuspendLayout();
            this.grpMatrixControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAlphabetSize)).BeginInit();
            this.grpChannelMatrix.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChannelMatrix)).BeginInit();
            this.grpNoisyResult.SuspendLayout();
            this.tableLayoutNoisy.SuspendLayout();
            this.SuspendLayout();

            // ── statusStrip ────────────────────────────────────────────────
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.toolStripStatusLabel });
            this.statusStrip.Location  = new System.Drawing.Point(0, 718);
            this.statusStrip.Name      = "statusStrip";
            this.statusStrip.Size      = new System.Drawing.Size(1024, 22);
            this.statusStrip.TabIndex  = 0;

            this.toolStripStatusLabel.Name    = "toolStripStatusLabel";
            this.toolStripStatusLabel.Text    = "Готово";
            this.toolStripStatusLabel.Spring  = true;
            this.toolStripStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // ── tabControl ─────────────────────────────────────────────────
            this.tabControl.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.tabControl.Controls.Add(this.tabNoiseless);
            this.tabControl.Controls.Add(this.tabNoisy);
            this.tabControl.Font          = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControl.Location      = new System.Drawing.Point(10, 10);
            this.tabControl.Name          = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size          = new System.Drawing.Size(1004, 702);
            this.tabControl.TabIndex      = 1;

            // ════════════════════════════════════════════════════════
            //  TAB 1  — Канал без шумов
            // ════════════════════════════════════════════════════════
            this.tabNoiseless.Controls.Add(this.grpNoiselessResult);
            this.tabNoiseless.Controls.Add(this.grpAlphabet);
            this.tabNoiseless.Controls.Add(this.grpMessageInput);
            this.tabNoiseless.Location = new System.Drawing.Point(4, 26);
            this.tabNoiseless.Name     = "tabNoiseless";
            this.tabNoiseless.Padding  = new System.Windows.Forms.Padding(6);
            this.tabNoiseless.Size     = new System.Drawing.Size(996, 672);
            this.tabNoiseless.TabIndex = 0;
            this.tabNoiseless.Text     = "Канал без шумов (Задание 1)";
            this.tabNoiseless.UseVisualStyleBackColor = true;

            // ── grpMessageInput ────────────────────────────────────────────
            this.grpMessageInput.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpMessageInput.Controls.Add(this.btnAnalyzeMsg);
            this.grpMessageInput.Controls.Add(this.txtMessage);
            this.grpMessageInput.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpMessageInput.Location = new System.Drawing.Point(9, 9);
            this.grpMessageInput.Name     = "grpMessageInput";
            this.grpMessageInput.Padding  = new System.Windows.Forms.Padding(8);
            this.grpMessageInput.Size     = new System.Drawing.Size(978, 90);
            this.grpMessageInput.TabIndex = 0;
            this.grpMessageInput.TabStop  = false;
            this.grpMessageInput.Text     = "Входное сообщение";
            this.txtMessage.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.txtMessage.Font     = new System.Drawing.Font("Consolas", 10F);
            this.txtMessage.Location = new System.Drawing.Point(11, 30);
            this.txtMessage.Name     = "txtMessage";
            this.txtMessage.Size     = new System.Drawing.Size(790, 23);
            this.txtMessage.TabIndex = 0;
            this.txtMessage.Text     = "hello world";
            this.btnAnalyzeMsg.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Right;
            this.btnAnalyzeMsg.Location = new System.Drawing.Point(812, 28);
            this.btnAnalyzeMsg.Name     = "btnAnalyzeMsg";
            this.btnAnalyzeMsg.Size     = new System.Drawing.Size(157, 28);
            this.btnAnalyzeMsg.TabIndex = 1;
            this.btnAnalyzeMsg.Text     = "Разобрать сообщение";
            this.btnAnalyzeMsg.UseVisualStyleBackColor = true;
            this.btnAnalyzeMsg.Click += new System.EventHandler(this.btnAnalyzeMsg_Click);
            // ── grpAlphabet ────────────────────────────────────────────────
            this.grpAlphabet.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpAlphabet.Controls.Add(this.dgvAlphabet);
            this.grpAlphabet.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpAlphabet.Location = new System.Drawing.Point(9, 108);
            this.grpAlphabet.Name     = "grpAlphabet";
            this.grpAlphabet.Padding  = new System.Windows.Forms.Padding(8);
            this.grpAlphabet.Size     = new System.Drawing.Size(978, 390);
            this.grpAlphabet.TabIndex = 1;
            this.grpAlphabet.TabStop  = false;
            this.grpAlphabet.Text     = "Алфавит сообщения";
            this.dgvAlphabet.AllowUserToAddRows    = false;
            this.dgvAlphabet.AllowUserToDeleteRows = false;
            this.dgvAlphabet.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.dgvAlphabet.AutoSizeColumnsMode          = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAlphabet.ColumnHeadersHeightSizeMode  = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAlphabet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSymbol, this.colFrequency, this.colProbability });
            this.dgvAlphabet.Font             = new System.Drawing.Font("Consolas", 9.5F);
            this.dgvAlphabet.Location         = new System.Drawing.Point(11, 24);
            this.dgvAlphabet.Name             = "dgvAlphabet";
            this.dgvAlphabet.RowHeadersWidth  = 40;
            this.dgvAlphabet.Size             = new System.Drawing.Size(956, 357);
            this.dgvAlphabet.TabIndex         = 0;
            this.colSymbol.HeaderText = "Символ";
            this.colSymbol.Name       = "colSymbol";
            this.colSymbol.ReadOnly   = true;
            this.colSymbol.SortMode   = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colFrequency.HeaderText = "Частота k_i";
            this.colFrequency.Name       = "colFrequency";
            this.colFrequency.ReadOnly   = true;
            this.colFrequency.SortMode   = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colProbability.HeaderText = "Вероятность p(x_i)";
            this.colProbability.Name       = "colProbability";
            this.colProbability.ReadOnly   = false;
            this.colProbability.SortMode   = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // ── grpNoiselessResult ─────────────────────────────────────────
            this.grpNoiselessResult.Anchor = System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpNoiselessResult.Controls.Add(this.btnClear);
            this.grpNoiselessResult.Controls.Add(this.btnCalcNoiseless);
            this.grpNoiselessResult.Controls.Add(this.tableLayoutResults);
            this.grpNoiselessResult.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpNoiselessResult.Location = new System.Drawing.Point(9, 507);
            this.grpNoiselessResult.Name     = "grpNoiselessResult";
            this.grpNoiselessResult.Padding  = new System.Windows.Forms.Padding(8);
            this.grpNoiselessResult.Size     = new System.Drawing.Size(978, 155);
            this.grpNoiselessResult.TabIndex = 2;
            this.grpNoiselessResult.TabStop  = false;
            this.grpNoiselessResult.Text     = "Результаты расчёта (Задание 1)";
            this.btnCalcNoiseless.Location = new System.Drawing.Point(11, 24);
            this.btnCalcNoiseless.Name     = "btnCalcNoiseless";
            this.btnCalcNoiseless.Size     = new System.Drawing.Size(140, 30);
            this.btnCalcNoiseless.TabIndex = 0;
            this.btnCalcNoiseless.Text     = "Рассчитать";
            this.btnCalcNoiseless.UseVisualStyleBackColor = true;
            this.btnCalcNoiseless.Click += new System.EventHandler(this.btnCalcNoiseless_Click);
            this.btnClear.Location = new System.Drawing.Point(161, 24);
            this.btnClear.Name     = "btnClear";
            this.btnClear.Size     = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text     = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.tableLayoutResults.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.tableLayoutResults.ColumnCount = 4;
            this.tableLayoutResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutResults.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutResults.Controls.Add(this.lblMsgLength,      0, 0);
            this.tableLayoutResults.Controls.Add(this.lblMsgLengthVal,   1, 0);
            this.tableLayoutResults.Controls.Add(this.lblAlphabetSize,   2, 0);
            this.tableLayoutResults.Controls.Add(this.lblAlphabetSizeVal,3, 0);
            this.tableLayoutResults.Controls.Add(this.lblSumProb,        0, 1);
            this.tableLayoutResults.Controls.Add(this.lblSumProbVal,     1, 1);
            this.tableLayoutResults.Controls.Add(this.lblEntropy,        2, 1);
            this.tableLayoutResults.Controls.Add(this.lblEntropyVal,     3, 1);
            this.tableLayoutResults.Controls.Add(this.lblTotalInfo,      0, 2);
            this.tableLayoutResults.Controls.Add(this.lblTotalInfoVal,   1, 2);
            this.tableLayoutResults.Location = new System.Drawing.Point(11, 62);
            this.tableLayoutResults.Name     = "tableLayoutResults";
            this.tableLayoutResults.RowCount = 3;
            this.tableLayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutResults.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutResults.Size     = new System.Drawing.Size(956, 84);
            this.tableLayoutResults.TabIndex = 2;
            this.lblMsgLength.AutoSize  = true;
            this.lblMsgLength.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMsgLength.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMsgLength.Text      = "Длина сообщения L:";
            this.lblMsgLength.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMsgLengthVal.AutoSize  = true;
            this.lblMsgLengthVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMsgLengthVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblMsgLengthVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMsgLengthVal.Text      = "—";
            this.lblMsgLengthVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAlphabetSize.AutoSize  = true;
            this.lblAlphabetSize.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblAlphabetSize.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAlphabetSize.Text      = "Объём алфавита n:";
            this.lblAlphabetSize.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAlphabetSizeVal.AutoSize  = true;
            this.lblAlphabetSizeVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblAlphabetSizeVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblAlphabetSizeVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblAlphabetSizeVal.Text      = "—";
            this.lblAlphabetSizeVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumProb.AutoSize  = true;
            this.lblSumProb.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblSumProb.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSumProb.Text      = "Сумма вероятностей Σp:";
            this.lblSumProb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSumProbVal.AutoSize  = true;
            this.lblSumProbVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblSumProbVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblSumProbVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSumProbVal.Text      = "—";
            this.lblSumProbVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEntropy.AutoSize  = true;
            this.lblEntropy.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblEntropy.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEntropy.Text      = "Энтропия H(X) [бит/символ]:";
            this.lblEntropy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblEntropyVal.AutoSize  = true;
            this.lblEntropyVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblEntropyVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblEntropyVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblEntropyVal.Text      = "—";
            this.lblEntropyVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalInfo.AutoSize  = true;
            this.lblTotalInfo.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalInfo.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalInfo.Text      = "Количество информации I [бит]:";
            this.lblTotalInfo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTotalInfoVal.AutoSize  = true;
            this.lblTotalInfoVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalInfoVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblTotalInfoVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalInfoVal.Text      = "—";
            this.lblTotalInfoVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // ════════════════════════════════════════════════════════
            //  TAB 2  — Канал с шумами
            // ════════════════════════════════════════════════════════
            this.tabNoisy.Controls.Add(this.grpNoisyResult);
            this.tabNoisy.Controls.Add(this.grpChannelMatrix);
            this.tabNoisy.Controls.Add(this.grpMatrixControl);
            this.tabNoisy.Location = new System.Drawing.Point(4, 26);
            this.tabNoisy.Name     = "tabNoisy";
            this.tabNoisy.Padding  = new System.Windows.Forms.Padding(6);
            this.tabNoisy.Size     = new System.Drawing.Size(996, 672);
            this.tabNoisy.TabIndex = 1;
            this.tabNoisy.Text     = "Канал с шумами (Задание 2)";
            this.tabNoisy.UseVisualStyleBackColor = true;
            // ── grpMatrixControl ───────────────────────────────────────────
            this.grpMatrixControl.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpMatrixControl.Controls.Add(this.lblSyncHint);
            this.grpMatrixControl.Controls.Add(this.btnSyncAlphabet);
            this.grpMatrixControl.Controls.Add(this.btnCalcNoisy);
            this.grpMatrixControl.Controls.Add(this.btnGenerateMatrix);
            this.grpMatrixControl.Controls.Add(this.lblAlphabetSizeN);
            this.grpMatrixControl.Controls.Add(this.numAlphabetSize);
            this.grpMatrixControl.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpMatrixControl.Location = new System.Drawing.Point(9, 9);
            this.grpMatrixControl.Name     = "grpMatrixControl";
            this.grpMatrixControl.Padding  = new System.Windows.Forms.Padding(8);
            this.grpMatrixControl.Size     = new System.Drawing.Size(978, 76);
            this.grpMatrixControl.TabIndex = 0;
            this.grpMatrixControl.TabStop  = false;
            this.grpMatrixControl.Text     = "Управление матрицей канала";
            this.lblAlphabetSizeN.AutoSize = true;
            this.lblAlphabetSizeN.Location = new System.Drawing.Point(11, 34);
            this.lblAlphabetSizeN.Name     = "lblAlphabetSizeN";
            this.lblAlphabetSizeN.Text     = "Размер алфавита n:";
            this.numAlphabetSize.Location = new System.Drawing.Point(145, 31);
            this.numAlphabetSize.Maximum  = new decimal(new int[] { 15, 0, 0, 0 });
            this.numAlphabetSize.Minimum  = new decimal(new int[] { 2,  0, 0, 0 });
            this.numAlphabetSize.Name     = "numAlphabetSize";
            this.numAlphabetSize.Size     = new System.Drawing.Size(55, 25);
            this.numAlphabetSize.TabIndex = 1;
            this.numAlphabetSize.Value    = new decimal(new int[] { 3,  0, 0, 0 });
            this.btnGenerateMatrix.Location = new System.Drawing.Point(215, 29);
            this.btnGenerateMatrix.Name     = "btnGenerateMatrix";
            this.btnGenerateMatrix.Size     = new System.Drawing.Size(220, 28);
            this.btnGenerateMatrix.TabIndex = 2;
            this.btnGenerateMatrix.Text     = "Сгенерировать случайную матрицу";
            this.btnGenerateMatrix.UseVisualStyleBackColor = true;
            this.btnGenerateMatrix.Click += new System.EventHandler(this.btnGenerateMatrix_Click);
            this.btnCalcNoisy.Location = new System.Drawing.Point(445, 29);
            this.btnCalcNoisy.Name     = "btnCalcNoisy";
            this.btnCalcNoisy.Size     = new System.Drawing.Size(200, 28);
            this.btnCalcNoisy.TabIndex = 3;
            this.btnCalcNoisy.Text     = "Рассчитать характеристики";
            this.btnCalcNoisy.UseVisualStyleBackColor = true;
            this.btnCalcNoisy.Click += new System.EventHandler(this.btnCalcNoisy_Click);
            this.btnSyncAlphabet.Location = new System.Drawing.Point(655, 29);
            this.btnSyncAlphabet.Name     = "btnSyncAlphabet";
            this.btnSyncAlphabet.Size     = new System.Drawing.Size(224, 28);
            this.btnSyncAlphabet.TabIndex = 4;
            this.btnSyncAlphabet.Text     = "Синхронизировать с Вкладкой 1";
            this.btnSyncAlphabet.UseVisualStyleBackColor = true;
            this.btnSyncAlphabet.Click += new System.EventHandler(this.btnSyncAlphabet_Click);
            this.lblSyncHint.AutoSize  = true;
            this.lblSyncHint.ForeColor = System.Drawing.Color.Gray;
            this.lblSyncHint.Location  = new System.Drawing.Point(886, 34);
            this.lblSyncHint.Name      = "lblSyncHint";
            this.lblSyncHint.Text      = "(если разобрано)";
            // ── grpChannelMatrix ───────────────────────────────────────────
            this.grpChannelMatrix.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpChannelMatrix.Controls.Add(this.dgvChannelMatrix);
            this.grpChannelMatrix.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpChannelMatrix.Location = new System.Drawing.Point(9, 94);
            this.grpChannelMatrix.Name     = "grpChannelMatrix";
            this.grpChannelMatrix.Padding  = new System.Windows.Forms.Padding(8);
            this.grpChannelMatrix.Size     = new System.Drawing.Size(978, 380);
            this.grpChannelMatrix.TabIndex = 1;
            this.grpChannelMatrix.TabStop  = false;
            this.grpChannelMatrix.Text     = "Канальная матрица совместных вероятностей P(x_j, y_k)";
            this.dgvChannelMatrix.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.dgvChannelMatrix.AllowUserToAddRows    = false;
            this.dgvChannelMatrix.AllowUserToDeleteRows = false;
            this.dgvChannelMatrix.AutoSizeColumnsMode         = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChannelMatrix.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChannelMatrix.Font            = new System.Drawing.Font("Consolas", 9.5F);
            this.dgvChannelMatrix.Location        = new System.Drawing.Point(11, 24);
            this.dgvChannelMatrix.Name            = "dgvChannelMatrix";
            this.dgvChannelMatrix.RowHeadersWidth = 60;
            this.dgvChannelMatrix.Size            = new System.Drawing.Size(956, 348);
            this.dgvChannelMatrix.TabIndex        = 0;
            // ── grpNoisyResult ─────────────────────────────────────────────
            this.grpNoisyResult.Anchor = System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Left
                | System.Windows.Forms.AnchorStyles.Right;
            this.grpNoisyResult.Controls.Add(this.lstSourceProbs);
            this.grpNoisyResult.Controls.Add(this.lblSourceProbsCaption);
            this.grpNoisyResult.Controls.Add(this.tableLayoutNoisy);
            this.grpNoisyResult.Font     = new System.Drawing.Font("Segoe UI", 9.5F);
            this.grpNoisyResult.Location = new System.Drawing.Point(9, 483);
            this.grpNoisyResult.Name     = "grpNoisyResult";
            this.grpNoisyResult.Padding  = new System.Windows.Forms.Padding(8);
            this.grpNoisyResult.Size     = new System.Drawing.Size(978, 180);
            this.grpNoisyResult.TabIndex = 2;
            this.grpNoisyResult.TabStop  = false;
            this.grpNoisyResult.Text     = "Результаты расчёта (Задание 2)";
            this.tableLayoutNoisy.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Left;
            this.tableLayoutNoisy.ColumnCount = 4;
            this.tableLayoutNoisy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.tableLayoutNoisy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutNoisy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.tableLayoutNoisy.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.tableLayoutNoisy.Controls.Add(this.lblMatrixSum,       0, 0);
            this.tableLayoutNoisy.Controls.Add(this.lblMatrixSumVal,    1, 0);
            this.tableLayoutNoisy.Controls.Add(this.lblMaxEntropy,      2, 0);
            this.tableLayoutNoisy.Controls.Add(this.lblMaxEntropyVal,   3, 0);
            this.tableLayoutNoisy.Controls.Add(this.lblSourceEntropy,   0, 1);
            this.tableLayoutNoisy.Controls.Add(this.lblSourceEntropyVal,1, 1);
            this.tableLayoutNoisy.Controls.Add(this.lblUnderload,       2, 1);
            this.tableLayoutNoisy.Controls.Add(this.lblUnderloadVal,    3, 1);
            this.tableLayoutNoisy.Location = new System.Drawing.Point(11, 24);
            this.tableLayoutNoisy.Name     = "tableLayoutNoisy";
            this.tableLayoutNoisy.RowCount = 2;
            this.tableLayoutNoisy.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutNoisy.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutNoisy.Size     = new System.Drawing.Size(800, 56);
            this.tableLayoutNoisy.TabIndex = 0;
            this.lblMatrixSum.AutoSize  = true;
            this.lblMatrixSum.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMatrixSum.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMatrixSum.Text      = "Сумма эл-тов матрицы:";
            this.lblMatrixSum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMatrixSumVal.AutoSize  = true;
            this.lblMatrixSumVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMatrixSumVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblMatrixSumVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMatrixSumVal.Text      = "—";
            this.lblMatrixSumVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaxEntropy.AutoSize  = true;
            this.lblMaxEntropy.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxEntropy.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMaxEntropy.Text      = "H_max [бит/символ]:";
            this.lblMaxEntropy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMaxEntropyVal.AutoSize  = true;
            this.lblMaxEntropyVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblMaxEntropyVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblMaxEntropyVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblMaxEntropyVal.Text      = "—";
            this.lblMaxEntropyVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSourceEntropy.AutoSize  = true;
            this.lblSourceEntropy.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblSourceEntropy.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSourceEntropy.Text      = "H(X) фактическое [бит/символ]:";
            this.lblSourceEntropy.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSourceEntropyVal.AutoSize  = true;
            this.lblSourceEntropyVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblSourceEntropyVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblSourceEntropyVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSourceEntropyVal.Text      = "—";
            this.lblSourceEntropyVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUnderload.AutoSize  = true;
            this.lblUnderload.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblUnderload.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUnderload.Text      = "Недогрузка ΔH / D [бит/сим / %]:";
            this.lblUnderload.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblUnderloadVal.AutoSize  = true;
            this.lblUnderloadVal.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.lblUnderloadVal.Font      = new System.Drawing.Font("Consolas", 10F);
            this.lblUnderloadVal.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblUnderloadVal.Text      = "—";
            this.lblUnderloadVal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSourceProbsCaption.AutoSize  = true;
            this.lblSourceProbsCaption.Font      = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSourceProbsCaption.Location  = new System.Drawing.Point(820, 24);
            this.lblSourceProbsCaption.Name      = "lblSourceProbsCaption";
            this.lblSourceProbsCaption.Text      = "Безусловные вер-ти P(x_j):";
            this.lstSourceProbs.Anchor = System.Windows.Forms.AnchorStyles.Top
                | System.Windows.Forms.AnchorStyles.Bottom
                | System.Windows.Forms.AnchorStyles.Right;
            this.lstSourceProbs.Font             = new System.Drawing.Font("Consolas", 9.5F);
            this.lstSourceProbs.FormattingEnabled = true;
            this.lstSourceProbs.ItemHeight        = 15;
            this.lstSourceProbs.Location          = new System.Drawing.Point(820, 44);
            this.lstSourceProbs.Name              = "lstSourceProbs";
            this.lstSourceProbs.Size              = new System.Drawing.Size(149, 124);
            this.lstSourceProbs.TabIndex          = 2;
            // ── MainForm ───────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1024, 740);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.Font        = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(900, 740);
            this.Name        = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Теория информации — Потери при передаче по зашумлённому каналу (Вариант 70)";
            // ── End Init ───────────────────────────────────────────────────
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabNoiseless.ResumeLayout(false);
            this.grpMessageInput.ResumeLayout(false);
            this.grpMessageInput.PerformLayout();
            this.grpAlphabet.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAlphabet)).EndInit();
            this.grpNoiselessResult.ResumeLayout(false);
            this.tableLayoutResults.ResumeLayout(false);
            this.tableLayoutResults.PerformLayout();
            this.tabNoisy.ResumeLayout(false);
            this.grpMatrixControl.ResumeLayout(false);
            this.grpMatrixControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAlphabetSize)).EndInit();
            this.grpChannelMatrix.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChannelMatrix)).EndInit();
            this.grpNoisyResult.ResumeLayout(false);
            this.grpNoisyResult.PerformLayout();
            this.tableLayoutNoisy.ResumeLayout(false);
            this.tableLayoutNoisy.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        // ── Field declarations ─────────────────────────────────────────────
        private System.Windows.Forms.StatusStrip           statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel  toolStripStatusLabel;
        private System.Windows.Forms.TabControl            tabControl;
        // Tab 1
        private System.Windows.Forms.TabPage               tabNoiseless;
        private System.Windows.Forms.GroupBox              grpMessageInput;
        private System.Windows.Forms.TextBox               txtMessage;
        private System.Windows.Forms.Button                btnAnalyzeMsg;
        private System.Windows.Forms.GroupBox              grpAlphabet;
        private System.Windows.Forms.DataGridView          dgvAlphabet;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSymbol;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrequency;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProbability;
        private System.Windows.Forms.GroupBox              grpNoiselessResult;
        private System.Windows.Forms.Button                btnCalcNoiseless;
        private System.Windows.Forms.Button                btnClear;
        private System.Windows.Forms.TableLayoutPanel      tableLayoutResults;
        private System.Windows.Forms.Label                 lblMsgLength;
        private System.Windows.Forms.Label                 lblMsgLengthVal;
        private System.Windows.Forms.Label                 lblAlphabetSize;
        private System.Windows.Forms.Label                 lblAlphabetSizeVal;
        private System.Windows.Forms.Label                 lblSumProb;
        private System.Windows.Forms.Label                 lblSumProbVal;
        private System.Windows.Forms.Label                 lblEntropy;
        private System.Windows.Forms.Label                 lblEntropyVal;
        private System.Windows.Forms.Label                 lblTotalInfo;
        private System.Windows.Forms.Label                 lblTotalInfoVal;
        // Tab 2
        private System.Windows.Forms.TabPage               tabNoisy;
        private System.Windows.Forms.GroupBox              grpMatrixControl;
        private System.Windows.Forms.Label                 lblAlphabetSizeN;
        private System.Windows.Forms.NumericUpDown         numAlphabetSize;
        private System.Windows.Forms.Button                btnGenerateMatrix;
        private System.Windows.Forms.Button                btnCalcNoisy;
        private System.Windows.Forms.Button                btnSyncAlphabet;
        private System.Windows.Forms.Label                 lblSyncHint;
        private System.Windows.Forms.GroupBox              grpChannelMatrix;
        private System.Windows.Forms.DataGridView          dgvChannelMatrix;
        private System.Windows.Forms.GroupBox              grpNoisyResult;
        private System.Windows.Forms.TableLayoutPanel      tableLayoutNoisy;
        private System.Windows.Forms.Label                 lblMatrixSum;
        private System.Windows.Forms.Label                 lblMatrixSumVal;
        private System.Windows.Forms.Label                 lblMaxEntropy;
        private System.Windows.Forms.Label                 lblMaxEntropyVal;
        private System.Windows.Forms.Label                 lblSourceEntropy;
        private System.Windows.Forms.Label                 lblSourceEntropyVal;
        private System.Windows.Forms.Label                 lblUnderload;
        private System.Windows.Forms.Label                 lblUnderloadVal;
        private System.Windows.Forms.Label                 lblSourceProbsCaption;
        private System.Windows.Forms.ListBox               lstSourceProbs;
    }
}
