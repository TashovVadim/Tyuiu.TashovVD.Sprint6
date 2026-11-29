using Tyuiu.TashovVD.Sprint6.Task3.V16.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task3.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        int[,] mtrx = { { 14, 1, -3, 1, 10 },
                        { 7, -3, 5, -4, 0 },
                        { -10, -19, -18,  -9, 19},
                        { -2, -2, -16, 2, -17},
                        { -16, 9, 5, -10, 16 }};
        private void buttonDone_Click(object sender, EventArgs e)
        {
            int columns = mtrx.GetLength(1);
            int rows = mtrx.GetLength(0);

            dataGridViewFunction.ColumnCount = columns;
            dataGridViewFunction.RowCount = rows;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewFunction.Columns[i].Width = 50;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewFunction.Rows[i].Cells[j].Value = Convert.ToString(ds.Calculate(mtrx)[i, j]);
                }
            }

        }
    }
}
