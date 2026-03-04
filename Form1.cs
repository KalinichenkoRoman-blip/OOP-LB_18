using System;
using System.Windows.Forms;

namespace Lab18_Variant9
{
    public partial class Form1 : Form
    {
        // Елементи інтерфейсу
        private TextBox txtArraySize;
        private TextBox txtArrayInput;
        private TextBox txtRows;
        private TextBox txtCols;
        private TextBox txtMatrixInput;
        private ListBox lstResults;
        private Button btnCreateArray;
        private Button btnCalculate;
        private Button btnCreateMatrix;
        private Button btnSwapCorners;

        private double[] arr;
        private double[,] matrix;
        private int rows, cols;

        public Form1()
        {
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Лабораторна робота №18 (Варіант 9)";
            this.Size = new System.Drawing.Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "Лабораторна робота №18 - Масиви в C#";
            lblTitle.Location = new System.Drawing.Point(20, 10);
            lblTitle.Font = new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold);
            lblTitle.Size = new System.Drawing.Size(500, 30);
            this.Controls.Add(lblTitle);

            //  ЗАВДАННЯ 1. Одновимірний масив 
            Label lblTask1 = new Label();
            lblTask1.Text = "ЗАВДАННЯ 1. Одновимірний масив";
            lblTask1.Location = new System.Drawing.Point(20, 50);
            lblTask1.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblTask1.Size = new System.Drawing.Size(300, 25);
            this.Controls.Add(lblTask1);

            // Введення розміру масиву
            Label lblSize = new Label();
            lblSize.Text = "Розмір масиву n:";
            lblSize.Location = new System.Drawing.Point(30, 85);
            lblSize.Size = new System.Drawing.Size(100, 20);
            this.Controls.Add(lblSize);

            txtArraySize = new TextBox();
            txtArraySize.Location = new System.Drawing.Point(140, 82);
            txtArraySize.Size = new System.Drawing.Size(60, 20);
            txtArraySize.Text = "5";
            this.Controls.Add(txtArraySize);

            btnCreateArray = new Button();
            btnCreateArray.Text = "Створити масив";
            btnCreateArray.Location = new System.Drawing.Point(220, 80);
            btnCreateArray.Size = new System.Drawing.Size(120, 25);
            btnCreateArray.Click += BtnCreateArray_Click;
            this.Controls.Add(btnCreateArray);

            // Введення елементів масиву
            Label lblInput = new Label();
            lblInput.Text = "Елементи масиву (через пробіл):";
            lblInput.Location = new System.Drawing.Point(30, 120);
            lblInput.Size = new System.Drawing.Size(200, 20);
            this.Controls.Add(lblInput);

            txtArrayInput = new TextBox();
            txtArrayInput.Location = new System.Drawing.Point(230, 117);
            txtArrayInput.Size = new System.Drawing.Size(300, 20);
            txtArrayInput.Text = "5 -3 2 -7 4";
            this.Controls.Add(txtArrayInput);

            // Кнопка для розрахунків
            btnCalculate = new Button();
            btnCalculate.Text = "Розрахувати";
            btnCalculate.Location = new System.Drawing.Point(540, 115);
            btnCalculate.Size = new System.Drawing.Size(100, 25);
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            //  ЗАВДАННЯ 2. Двовимірний масив 
            Label lblTask2 = new Label();
            lblTask2.Text = "ЗАВДАННЯ 2. Двовимірний масив";
            lblTask2.Location = new System.Drawing.Point(20, 160);
            lblTask2.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblTask2.Size = new System.Drawing.Size(300, 25);
            this.Controls.Add(lblTask2);

            // Введення розмірів матриці
            Label lblRows = new Label();
            lblRows.Text = "Рядки:";
            lblRows.Location = new System.Drawing.Point(30, 195);
            lblRows.Size = new System.Drawing.Size(50, 20);
            this.Controls.Add(lblRows);

            txtRows = new TextBox();
            txtRows.Location = new System.Drawing.Point(80, 192);
            txtRows.Size = new System.Drawing.Size(50, 20);
            txtRows.Text = "3";
            this.Controls.Add(txtRows);

            Label lblCols = new Label();
            lblCols.Text = "Стовпці:";
            lblCols.Location = new System.Drawing.Point(140, 195);
            lblCols.Size = new System.Drawing.Size(60, 20);
            this.Controls.Add(lblCols);

            txtCols = new TextBox();
            txtCols.Location = new System.Drawing.Point(200, 192);
            txtCols.Size = new System.Drawing.Size(50, 20);
            txtCols.Text = "3";
            this.Controls.Add(txtCols);

            btnCreateMatrix = new Button();
            btnCreateMatrix.Text = "Створити матрицю";
            btnCreateMatrix.Location = new System.Drawing.Point(260, 190);
            btnCreateMatrix.Size = new System.Drawing.Size(130, 25);
            btnCreateMatrix.Click += BtnCreateMatrix_Click;
            this.Controls.Add(btnCreateMatrix);

            // Введення елементів матриці
            Label lblMatrixInput = new Label();
            lblMatrixInput.Text = "Елементи матриці (через пробіл по рядках):";
            lblMatrixInput.Location = new System.Drawing.Point(30, 230);
            lblMatrixInput.Size = new System.Drawing.Size(280, 20);
            this.Controls.Add(lblMatrixInput);

            txtMatrixInput = new TextBox();
            txtMatrixInput.Location = new System.Drawing.Point(310, 227);
            txtMatrixInput.Size = new System.Drawing.Size(330, 20);
            txtMatrixInput.Text = "1 2 3 4 5 6 7 8 9";
            this.Controls.Add(txtMatrixInput);

            btnSwapCorners = new Button();
            btnSwapCorners.Text = "Обміняти кути";
            btnSwapCorners.Location = new System.Drawing.Point(650, 225);
            btnSwapCorners.Size = new System.Drawing.Size(120, 25);
            btnSwapCorners.Click += BtnSwapCorners_Click;
            this.Controls.Add(btnSwapCorners);

            // Список результатів
            Label lblResults = new Label();
            lblResults.Text = "РЕЗУЛЬТАТИ:";
            lblResults.Location = new System.Drawing.Point(20, 270);
            lblResults.Font = new System.Drawing.Font("Arial", 12, System.Drawing.FontStyle.Bold);
            lblResults.Size = new System.Drawing.Size(200, 25);
            this.Controls.Add(lblResults);

            lstResults = new ListBox();
            lstResults.Location = new System.Drawing.Point(20, 300);
            lstResults.Size = new System.Drawing.Size(840, 330);
            lstResults.Font = new System.Drawing.Font("Consolas", 10);
            lstResults.HorizontalScrollbar = true;
            this.Controls.Add(lstResults);
        }

        private void BtnCreateArray_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(txtArraySize.Text);
                arr = new double[n];
                lstResults.Items.Clear();
                lstResults.Items.Add($"Створено масив розміром {n}");
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть ціле число.");
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (arr == null)
                {
                    MessageBox.Show("Спочатку створіть масив!");
                    return;
                }

                // Зчитуємо елементи масиву
                string[] elements = txtArrayInput.Text.Split(' ');
                if (elements.Length != arr.Length)
                {
                    MessageBox.Show($"Потрібно ввести {arr.Length} чисел!");
                    return;
                }

                for (int i = 0; i < arr.Length; i++)
                {
                    arr[i] = Convert.ToDouble(elements[i]);
                }

                lstResults.Items.Clear();
                lstResults.Items.Add("  ЗАВДАННЯ 1. Одновимірний масив  ");

                // Виводимо початковий масив
                string startArray = "Початковий масив: ";
                for (int i = 0; i < arr.Length; i++)
                {
                    startArray += arr[i] + " ";
                }
                lstResults.Items.Add(startArray);

                // а) Кількість від'ємних елементів
                int countNegative = 0;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] < 0)
                    {
                        countNegative++;
                    }
                }
                lstResults.Items.Add($"а) Кількість від'ємних елементів: {countNegative}");

                // б) Сума модулів елементів після мінімального за модулем
                // Знаходимо мінімальний за модулем елемент
                double minAbs = Math.Abs(arr[0]);
                int minAbsIndex = 0;

                for (int i = 1; i < arr.Length; i++)
                {
                    if (Math.Abs(arr[i]) < minAbs)
                    {
                        minAbs = Math.Abs(arr[i]);
                        minAbsIndex = i;
                    }
                }
                lstResults.Items.Add($"Мінімальний за модулем елемент: |{arr[minAbsIndex]}| = {minAbs} (індекс {minAbsIndex})");

                // Сума модулів елементів після мінімального за модулем
                double sumAfterMinAbs = 0;
                for (int i = minAbsIndex + 1; i < arr.Length; i++)
                {
                    sumAfterMinAbs += Math.Abs(arr[i]);
                }
                lstResults.Items.Add($"б) Сума модулів після мінімального за модулем: {sumAfterMinAbs}");

                // Заміна від'ємних елементів їх квадратами
                lstResults.Items.Add("  Перетворення масиву  ");
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] < 0)
                    {
                        arr[i] = arr[i] * arr[i];
                    }
                }

                string afterReplace = "Після заміни від'ємних на квадрати: ";
                for (int i = 0; i < arr.Length; i++)
                {
                    afterReplace += arr[i] + " ";
                }
                lstResults.Items.Add(afterReplace);

                // Сортування масиву за зростанням
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    for (int j = i + 1; j < arr.Length; j++)
                    {
                        if (arr[i] > arr[j])
                        {
                            double temp = arr[i];
                            arr[i] = arr[j];
                            arr[j] = temp;
                        }
                    }
                }

                string sortedArray = "Після сортування за зростанням: ";
                for (int i = 0; i < arr.Length; i++)
                {
                    sortedArray += arr[i] + " ";
                }
                lstResults.Items.Add(sortedArray);
            }
            catch
            {
                MessageBox.Show("Помилка! Перевірте введені дані.");
            }
        }

        private void BtnCreateMatrix_Click(object sender, EventArgs e)
        {
            try
            {
                rows = Convert.ToInt32(txtRows.Text);
                cols = Convert.ToInt32(txtCols.Text);
                matrix = new double[rows, cols];
                lstResults.Items.Clear();
                lstResults.Items.Add($"Створено матрицю {rows}x{cols}");
            }
            catch
            {
                MessageBox.Show("Помилка! Введіть цілі числа.");
            }
        }

        private void BtnSwapCorners_Click(object sender, EventArgs e)
        {
            try
            {
                if (matrix == null)
                {
                    MessageBox.Show("Спочатку створіть матрицю!");
                    return;
                }

                // Зчитуємо елементи матриці
                string[] elements = txtMatrixInput.Text.Split(' ');
                if (elements.Length != rows * cols)
                {
                    MessageBox.Show($"Потрібно ввести {rows * cols} чисел!");
                    return;
                }

                int index = 0;
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        matrix[i, j] = Convert.ToDouble(elements[index]);
                        index++;
                    }
                }

                lstResults.Items.Add("\n  ЗАВДАННЯ 2. Двовимірний масив  ");

                // Виводимо початкову матрицю
                lstResults.Items.Add("Початкова матриця:");
                for (int i = 0; i < rows; i++)
                {
                    string row = "";
                    for (int j = 0; j < cols; j++)
                    {
                        row += matrix[i, j] + "\t";
                    }
                    lstResults.Items.Add(row);
                }

                // Запам'ятовуємо кутові елементи
                double topLeft = matrix[0, 0];
                double topRight = matrix[0, cols - 1];
                double bottomLeft = matrix[rows - 1, 0];
                double bottomRight = matrix[rows - 1, cols - 1];

                lstResults.Items.Add("\nКутові елементи:");
                lstResults.Items.Add($"Верхній лівий: {topLeft}");
                lstResults.Items.Add($"Верхній правий: {topRight}");
                lstResults.Items.Add($"Нижній лівий: {bottomLeft}");
                lstResults.Items.Add($"Нижній правий: {bottomRight}");

                // а) Міняємо місцями верхній правий і нижній лівий
                double temp = matrix[0, cols - 1];
                matrix[0, cols - 1] = matrix[rows - 1, 0];
                matrix[rows - 1, 0] = temp;

                lstResults.Items.Add("\nа) Після обміну верхнього правого і нижнього лівого:");
                for (int i = 0; i < rows; i++)
                {
                    string row = "";
                    for (int j = 0; j < cols; j++)
                    {
                        row += matrix[i, j] + "\t";
                    }
                    lstResults.Items.Add(row);
                }

                // б) Міняємо місцями нижній правий і верхній лівий
                temp = matrix[rows - 1, cols - 1];
                matrix[rows - 1, cols - 1] = matrix[0, 0];
                matrix[0, 0] = temp;

                lstResults.Items.Add("б) Після обміну нижнього правого і верхнього лівого:");
                for (int i = 0; i < rows; i++)
                {
                    string row = "";
                    for (int j = 0; j < cols; j++)
                    {
                        row += matrix[i, j] + "\t";
                    }
                    lstResults.Items.Add(row);
                }
            }
            catch
            {
                MessageBox.Show("Помилка! Перевірте введені дані.");
            }
        }
    }
}
