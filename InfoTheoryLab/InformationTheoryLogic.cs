using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace InfoTheoryLab
{
    /// <summary>
    /// Статический класс с бизнес-логикой для расчётов по теории информации.
    /// Вариант 70: Задание 1 [пункт 2] + Задание 2 [пункт 28].
    /// </summary>
    public static class InformationTheoryLogic
    {
        // ─────────────────────────────────────────────────────────────
        //  ЗАДАНИЕ 1 — Канал без шумов
        // ─────────────────────────────────────────────────────────────
        /// <summary>
        /// Разбирает сообщение и возвращает словарь «символ → число вхождений».
        /// </summary>
        public static Dictionary<char, int> GetFrequencies(string message)
        {
            if (message == null) throw new ArgumentNullException(nameof(message));

            var freq = new Dictionary<char, int>();
            foreach (char c in message)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }
            return freq;
        }

        /// <summary>
        /// Вычисляет вероятность каждого символа: p(x_i) = k_i / L.
        /// </summary>
        public static Dictionary<char, double> GetProbabilities(Dictionary<char, int> frequencies, int messageLength)
        {
            if (frequencies == null) throw new ArgumentNullException(nameof(frequencies));
            if (messageLength <= 0) throw new ArgumentException("Длина сообщения должна быть > 0.", nameof(messageLength));
            var probs = new Dictionary<char, double>();
            foreach (var kv in frequencies)
                probs[kv.Key] = (double)kv.Value / messageLength;
            return probs;
        }
        /// <summary>
        /// Энтропия первого порядка H(X) = -Σ p(x_i) * log2(p(x_i))  [бит/символ].
        /// Если p(x_i) == 0, слагаемое принимается равным 0.
        /// </summary>
        public static double CalcEntropy(IEnumerable<double> probabilities)
        {
            if (probabilities == null) throw new ArgumentNullException(nameof(probabilities));
            double h = 0.0;
            foreach (double p in probabilities)
            {
                if (p > 0.0)
                    h -= p * Math.Log(p, 2);
            }
            return h;
        }
        /// <summary>
        /// Общее количество информации в сообщении: I = L * H(X)  [бит].
        /// </summary>
        public static double CalcTotalInformation(int messageLength, double entropy)
        {
            return messageLength * entropy;
        }
        /// <summary>
        /// Проверяет, что все вероятности ≥ 0 и |Σ p_i - 1| ≤ tolerance.
        /// Возвращает null при успехе или строку с описанием ошибки.
        /// </summary>
        public static string ValidateProbabilities(IList<double> probs, double tolerance = 1e-4)
        {
            if (probs == null || probs.Count == 0)
                return "Таблица вероятностей пуста.";
            foreach (double p in probs)
            {
                if (p < 0.0)
                    return $"Обнаружена отрицательная вероятность ({p:F6}). Все значения должны быть ≥ 0.";
            }
            double sum = probs.Sum();
            if (Math.Abs(sum - 1.0) > tolerance)
                return $"Сумма вероятностей равна {sum:F6}, но должна быть равна 1.0 (допуск ±{tolerance}).";
            return null; // OK
        }
        /// <summary>
        /// Пытается разобрать строку как число double, принимая как точку, так и запятую
        /// в качестве десятичного разделителя.
        /// </summary>
        public static bool TryParseDouble(string s, out double value)
        {
            if (s == null) { value = 0; return false; }
            string normalized = s.Replace(',', '.');
            return double.TryParse(normalized,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out value);
        }
        // ─────────────────────────────────────────────────────────────
        //  ЗАДАНИЕ 2 — Зашумлённый канал
        // ─────────────────────────────────────────────────────────────
        /// <summary>
        /// Генерирует случайную матрицу совместных вероятностей размером n×m,
        /// нормированную так, чтобы сумма всех элементов строго равнялась 1.
        /// </summary>
        public static double[,] GenerateRandomMatrix(int n, int m, Random rng = null)
        {
            if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));
            if (m <= 0) throw new ArgumentOutOfRangeException(nameof(m));
            if (rng == null) rng = new Random();
            double[,] matrix = new double[n, m];
            double total = 0.0;
            // Заполняем случайными положительными значениями
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    double val = rng.NextDouble() + 1e-6; // исключаем ноль
                    matrix[i, j] = val;
                    total += val;
                }
            // Нормируем
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    matrix[i, j] /= total;
            return matrix;
        }
        /// <summary>
        /// Вычисляет безусловные вероятности источника P(x_j) = сумма j-й строки.
        /// </summary>
        public static double[] CalcSourceProbabilities(double[,] matrix)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            double[] px = new double[n];
            for (int i = 0; i < n; i++)
            {
                double rowSum = 0.0;
                for (int j = 0; j < m; j++)
                    rowSum += matrix[i, j];
                px[i] = rowSum;
            }
            return px;
        }
        /// <summary>
        /// Максимальная энтропия источника: H_max = log2(n)  [бит/символ].
        /// </summary>
        public static double CalcMaxEntropy(int n)
        {
            if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));
            return Math.Log(n, 2);
        }
        /// <summary>
        /// Недогрузка символов алфавита источника: delta_H = H_max - H(X)  [бит/символ].
        /// </summary>
        public static double CalcUnderload(double hMax, double hActual)
        {
            return hMax - hActual;
        }
        /// <summary>
        /// Относительная недогрузка: D = (delta_H / H_max) * 100  [%].
        /// </summary>
        public static double CalcRelativeUnderload(double deltaH, double hMax)
        {
            if (Math.Abs(hMax) < 1e-15) return 0.0;
            return deltaH / hMax * 100.0;
        }
        /// <summary>
        /// Пытается считать матрицу из двумерного массива строк (из DataGridView).
        /// Возвращает null при успехе или строку ошибки.
        /// </summary>
        public static string TryParseMatrix(string[,] rawValues, out double[,] matrix)
        {
            if (rawValues == null) throw new ArgumentNullException(nameof(rawValues));
            int n = rawValues.GetLength(0);
            int m = rawValues.GetLength(1);
            matrix = new double[n, m];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    if (!TryParseDouble(rawValues[i, j], out double val))
                        return $"Ячейка [{i + 1},{j + 1}]: «{rawValues[i, j]}» не является допустимым числом.";
                    if (val < 0.0)
                        return $"Ячейка [{i + 1},{j + 1}]: значение {val:F6} отрицательно. Все вероятности должны быть ≥ 0.";
                    matrix[i, j] = val;
                }
            return null; // OK
        }
        /// <summary>
        /// Проверяет, что сумма всех элементов матрицы близка к 1.
        /// Возвращает null при успехе или строку ошибки.
        /// </summary>
        public static string ValidateMatrixSum(double[,] matrix, double tolerance = 1e-4)
        {
            if (matrix == null) throw new ArgumentNullException(nameof(matrix));
            double total = 0.0;
            int n = matrix.GetLength(0);
            int m = matrix.GetLength(1);
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    total += matrix[i, j];
            if (Math.Abs(total - 1.0) > tolerance)
                return $"Сумма элементов матрицы равна {total:F6}, но должна быть 1.0 (допуск ±{tolerance}).";
            return null; // OK
        }
    }
}
