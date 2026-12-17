using Infragistics.Win.UltraWinGrid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KB1817_UltraGrid_ConditionalRowStyling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ultraGrid1.DataSource = GetData();
        }

        private DataTable GetData()
        {
            DataTable dt = new DataTable();

            // Columns
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("ProductName", typeof(String));
            dt.Columns.Add("StockedAmount", typeof(int));

            // Rows
            dt.Rows.Add(new object[] { 0, "えんぴつ", 50 });
            dt.Rows.Add(new object[] { 1, "3色ボールペン", 31 });
            dt.Rows.Add(new object[] { 2, "のり", 37 });
            dt.Rows.Add(new object[] { 3, "定規", 6 });
            dt.Rows.Add(new object[] { 4, "リングファイル", 62 });
            dt.Rows.Add(new object[] { 5, "ノート", 59 });
            dt.Rows.Add(new object[] { 6, "筆箱", 94 });
            dt.Rows.Add(new object[] { 7, "消しゴム", 4 });
            dt.Rows.Add(new object[] { 8, "マジックペン", 21 });
            dt.Rows.Add(new object[] { 9, "ネックストラップ", 38 });

            // Primary key
            dt.PrimaryKey = new DataColumn[] { dt.Columns["ProductID"] };

            return dt;
        }

        private void ultraGrid1_InitializeLayout(object sender, Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs e)
        {
            // Appearanceのプロパティに直接値を指定するとメモリの消費量が上がってしまうので、
            // InitializeLayoutで必要なAppearanceオブジェクトを作成しておきます。
            // https://jp.infragistics.com/help/winforms/wingrid-memory-usage

            Infragistics.Win.Appearance pinkAppearance = e.Layout.Appearances.Add("myPinkAppearance");
            pinkAppearance.BackColor = Color.Pink;

            Infragistics.Win.Appearance whiteAppearance = e.Layout.Appearances.Add("myWhiteAppearance");
            whiteAppearance.BackColor = Color.White;
        }

        private void ultraGrid1_InitializeRow(object sender, Infragistics.Win.UltraWinGrid.InitializeRowEventArgs e)
        {
            // "StockedAmount" 列の値が20未満の場合は、ピンク色の背景色を付けます。
            if ((int)e.Row.Cells["StockedAmount"].Value < 20)
            {
                e.Row.Appearance = e.Row.Band.Layout.Appearances["myPinkAppearance"];
            }
            // "StockedAmount" 列の値が20未満ではない場合は、白の背景色を付けます。
            else
            {
                e.Row.Appearance = e.Row.Band.Layout.Appearances["myWhiteAppearance"];
            }
        }
    }
}
