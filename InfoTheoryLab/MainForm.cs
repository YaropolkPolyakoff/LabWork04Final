// MainForm.cs — главная форма приложения.
// Лабораторная работа: «Потери при передаче информации по зашумлённому каналу связи», Вариант 70.
// Задание 1 [пункт 2] — канал без шумов; Задание 2 [пункт 28] — зашумлённый канал.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InfoTheoryLab
{
    public partial class MainForm : Form
    {
        // Количество уникальных символов из Вкладки 1 (для синхронизации с Вкладкой 2).
        private int _alphabetSizeFromTab1 = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ═══════════════════════════════════════════════════════════════════

        /// <summary>Выводит сообщение в строку состояния и меняет её цвет.</summary>
        private void SetStatus(string message, bool isError = false)
        {
            toolStripStatusLabel.Text      = message;
            toolStripStatusLabel.ForeColor = isError ? Color.DarkRed : Color.Black;
        }

        /// <summary>Отображает имя символа: пробел → "[пробел]", прочие → сам символ.</summary>
        private static string DisplayChar(char c)
        {
            return c == ' ' ? "[пробел]" : c.ToString();
        }

        // ═══════════════════════════════════════════════════════════════════
        //  ВКЛАДКА 1 — Канал без шумов
        // ═══════════════════════════════════════════════════════════════════
        /// <summary>
        /// Разбирает сообщение: формирует таблицу алфавита с частотами и вероятностями.
        /// </summary>
        private void btnAnalyzeMsg_Click(object sender, EventArgs e)
        {
            string message = txtMessage.Text; // учитываем все символы, включая пробелы

            if (message.Length == 0)
            {
                SetStatus("Сообщение пустое — введите текст.", isError: true);
                MessageBox.Show("Поле сообщения не должно быть пустым.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int L = message.Length;
            Dictionary<char, int> frequencies = InformationTheoryLogic.GetFrequencies(message);
            Dictionary<char, double> probs    = InformationTheoryLogic.GetProbabilities(frequencies, L);
            dgvAlphabet.Rows.Clear();
            foreach (var kv in frequencies.OrderByDescending(x => x.Value))
            {
                char   sym  = kv.Key;
                int    freq = kv.Value;
                double prob = probs[sym];
                dgvAlphabet.Rows.Add(DisplayChar(sym), freq, prob.ToString("F6"));
            }
            _alphabetSizeFromTab1 = frequencies.Count;
            // Обновляем счётчики, не запуская полный расчёт
            lblMsgLengthVal.Text    = L.ToString();
            lblAlphabetSizeVal.Text = _alphabetSizeFromTab1.ToString();
            lblSumProbVal.Text      = "1.000000";
            lblEntropyVal.Text      = "—";
            lblTotalInfoVal.Text    = "—";
            SetStatus($"Сообщение разобрано: L = {L}, алфавит n = {_alphabetSizeFromTab1} символов.");
        }
        /// <summary>
        /// Считывает вероятности из таблицы (пользователь мог их отредактировать),
        /// проверяет корректность и рассчитывает H(X) и I.
        /// </summary>
        private void btnCalcNoiseless_Click(object sender, EventArgs e)
        {
            if (dgvAlphabet.Rows.Count == 0)
            {
                SetStatus("Сначала разберите сообщение (кнопка «Разобрать сообщение»).", isError: true);
                MessageBox.Show("Таблица алфавита пуста. Нажмите «Разобрать сообщение».",
                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Считываем вероятности, поддерживая и точку, и запятую
            var probs = new List<double>();
            for (int i = 0; i < dgvAlphabet.Rows.Count; i++)
            {
                string raw = dgvAlphabet.Rows[i].Cells[colProbability.Index].Value?.ToString() ?? string.Empty;
                if (!InformationTheoryLogic.TryParseDouble(raw, out double p))
                {
                    string msg = $"Строка {i + 1}: значение «{raw}» не является допустимым числом.";
                    SetStatus(msg, isError: true);
                    MessageBox.Show(msg, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                probs.Add(p);
            }
            // Валидация суммы
            string validationError = InformationTheoryLogic.ValidateProbabilities(probs);
            if (validationError != null)
            {
                SetStatus(validationError, isError: true);
                MessageBox.Show(validationError, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            double sumP    = probs.Sum();
            double entropy = InformationTheoryLogic.CalcEntropy(probs);
            // Восстанавливаем длину сообщения из поля
            int L = 0;
            if (!int.TryParse(lblMsgLengthVal.Text, out L) || L <= 0)
            {
                // Если длина не установлена (пользователь не нажимал «Разобрать»), используем
                // длину текстового поля как запасной вариант.
                L = txtMessage.Text.Length;
            }
            double totalInfo = InformationTheoryLogic.CalcTotalInformation(L, entropy);
            // Вывод результатов
            lblMsgLengthVal.Text    = L.ToString();
            lblAlphabetSizeVal.Text = probs.Count.ToString();
            lblSumProbVal.Text      = sumP.ToString("F6");
            lblEntropyVal.Text      = entropy.ToString("F6") + " бит/символ";
            lblTotalInfoVal.Text    = totalInfo.ToString("F4") + " бит";
            SetStatus($"Расчёт завершён: H(X) = {entropy:F6} бит/символ, I = {totalInfo:F4} бит.");
        }
        /// <summary>Очищает таблицу алфавита и все поля результатов Вкладки 1.</summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvAlphabet.Rows.Clear();
            txtMessage.Clear();
            _alphabetSizeFromTab1 = 0;
            lblMsgLengthVal.Text    = "—";
            lblAlphabetSizeVal.Text = "—";
            lblSumProbVal.Text      = "—";
            lblEntropyVal.Text      = "—";
            lblTotalInfoVal.Text    = "—";
            SetStatus("Данные Вкладки 1 очищены.");
        }
        // ═══════════════════════════════════════════════════════════════════
        //  ВКЛАДКА 2 — Канал с шумами
        // ═══════════════════════════════════════════════════════════════════
        /// <summary>
        /// Генерирует случайную матрицу n×n совместных вероятностей и заполняет dgvChannelMatrix.
        /// </summary>
        private void btnGenerateMatrix_Click(object sender, EventArgs e)
        {
            int n = (int)numAlphabetSize.Value;
            double[,] matrix = InformationTheoryLogic.GenerateRandomMatrix(n, n);
            PopulateChannelMatrixGrid(matrix, n);
            SetStatus($"Случайная матрица {n}×{n} сгенерирована и нормирована (сумма = 1).");
        }
        /// <summary>
        /// Синхронизирует размер алфавита n на Вкладке 2 с числом уникальных символов из Вкладки 1.
        /// </summary>
        private void btnSyncAlphabet_Click(object sender, EventArgs e)
        {
            if (_alphabetSizeFromTab1 < 2)
            {
                SetStatus("Сначала разберите сообщение на Вкладке 1.", isError: true);
                MessageBox.Show(
                    "Данные с Вкладки 1 недоступны. Нажмите «Разобрать сообщение» на первой вкладке.",
                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int n = Math.Min(_alphabetSizeFromTab1, (int)numAlphabetSize.Maximum);
            numAlphabetSize.Value = n;
            SetStatus($"Размер алфавита синхронизирован: n = {n}.");
        }
        /// <summary>
        /// Считывает матрицу из dgvChannelMatrix, выполняет валидацию и рассчитывает характеристики.
        /// </summary>
        private void btnCalcNoisy_Click(object sender, EventArgs e)
        {
            int n = dgvChannelMatrix.Rows.Count;
            int m = dgvChannelMatrix.Columns.Count;
            if (n == 0 || m == 0)
            {
                SetStatus("Матрица пуста. Сначала сгенерируйте или заполните матрицу.", isError: true);
                MessageBox.Show("Матрица канала не заполнена.",
                    "Нет данных", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Считываем сырые значения из таблицы
            var rawValues = new string[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    rawValues[i, j] = dgvChannelMatrix.Rows[i].Cells[j].Value?.ToString() ?? string.Empty;
            // Парсинг
            string parseError = InformationTheoryLogic.TryParseMatrix(rawValues, out double[,] matrix);
            if (parseError != null)
            {
                SetStatus(parseError, isError: true);
                MessageBox.Show(parseError, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Валидация суммы матрицы
            string matrixSumError = InformationTheoryLogic.ValidateMatrixSum(matrix);
            if (matrixSumError != null)
            {
                SetStatus(matrixSumError, isError: true);
                MessageBox.Show(matrixSumError, "Ошибка валидации",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Расчёты
            double[] px       = InformationTheoryLogic.CalcSourceProbabilities(matrix);
            double   hMax     = InformationTheoryLogic.CalcMaxEntropy(n);
            double   hActual  = InformationTheoryLogic.CalcEntropy(px);
            double   deltaH   = InformationTheoryLogic.CalcUnderload(hMax, hActual);
            double   relD     = InformationTheoryLogic.CalcRelativeUnderload(deltaH, hMax);
            double   matSum   = 0.0;
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    matSum += matrix[i, j];
            // Вывод результатов
            lblMatrixSumVal.Text     = matSum.ToString("F6");
            lblMaxEntropyVal.Text    = hMax.ToString("F6") + " бит/символ";
            lblSourceEntropyVal.Text = hActual.ToString("F6") + " бит/символ";
            lblUnderloadVal.Text     = $"{deltaH:F6} бит/сим  /  {relD:F4} %";
            // Список безусловных вероятностей
            lstSourceProbs.Items.Clear();
            for (int j = 0; j < n; j++)
                lstSourceProbs.Items.Add($"P(x{j + 1}) = {px[j]:F6}");
            SetStatus($"Расчёт завершён: H_max = {hMax:F4}, H(X) = {hActual:F4}, ΔH = {deltaH:F4}, D = {relD:F2} %");
        }
        // ═══════════════════════════════════════════════════════════════════
        //  УТИЛИТЫ ТАБЛИЦЫ МАТРИЦЫ
        // ═══════════════════════════════════════════════════════════════════
        /// <summary>
        /// Заполняет dgvChannelMatrix значениями из матрицы double[n,m],
        /// устанавливая заголовки строк x1…xn и столбцов y1…ym.
        /// </summary>
        private void PopulateChannelMatrixGrid(double[,] matrix, int n)
        {
            int m = matrix.GetLength(1);
            dgvChannelMatrix.Rows.Clear();
            dgvChannelMatrix.Columns.Clear();
            // Добавляем столбцы y1…ym
            for (int j = 0; j < m; j++)
            {
                var col = new DataGridViewTextBoxColumn
                {
                    HeaderText = $"y{j + 1}",
                    Name       = $"colY{j + 1}",
                    SortMode   = DataGridViewColumnSortMode.NotSortable
                };
                dgvChannelMatrix.Columns.Add(col);
            }
            // Добавляем строки x1…xn
            for (int i = 0; i < n; i++)
            {
                var rowValues = new object[m];
                for (int j = 0; j < m; j++)
                    rowValues[j] = matrix[i, j].ToString("F6");
                int rowIdx = dgvChannelMatrix.Rows.Add(rowValues);
                dgvChannelMatrix.Rows[rowIdx].HeaderCell.Value = $"x{i + 1}";
            }
            dgvChannelMatrix.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Сбрасываем результаты, чтобы не показывать устаревшие данные
            lblMatrixSumVal.Text     = "—";
            lblMaxEntropyVal.Text    = "—";
            lblSourceEntropyVal.Text = "—";
            lblUnderloadVal.Text     = "—";
            lstSourceProbs.Items.Clear();
        }
    }
}
