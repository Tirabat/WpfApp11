using System;
using System.Data;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int rows = 15;
            int cols = 15;
            int[,] a = new int[rows, cols];
            Random rand = new Random();

            DataTable dt = new DataTable();
            for (int j = 0; j < cols; j++)
            {
                dt.Columns.Add($"Col{j}", typeof(int));
            }

            for (int i = 0; i < rows; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < cols; j++)
                {
                    a[i, j] = rand.Next(-100, 100);
                    row[j] = a[i, j];
                }
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;

            int minDiag = a[0, cols - 1];
            for (int i = 1; i < rows; i++)
            {
                if (a[i, cols - 1 - i] < minDiag)
                {
                    minDiag = a[i, cols - 1 - i];
                }
            }

            int minPositiveCount = int.MaxValue;
            int bestColumnIndex = -1;

            for (int j = 0; j < cols; j++)
            {
                int count = 0;
                for (int i = 0; i < rows; i++)
                {
                    if (a[i, j] > 0)
                    {
                        count++;
                    }
                }

                if (count < minPositiveCount)
                {
                    minPositiveCount = count;
                    bestColumnIndex = j;
                }
            }

            textBox1.Text = $"Мин. на доп. диагонали: {minDiag} | Столбец №{bestColumnIndex + 1} (полож. эл-тов: {minPositiveCount})";
        }
    }
}