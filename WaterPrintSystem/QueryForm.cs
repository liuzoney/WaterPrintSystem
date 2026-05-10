using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WaterPrintSystem
{
    public partial class QueryForm : Form
    {
        private int dataRowIndex = 0;  //记录数据视图右键行索引
        public QueryForm()
        {
            InitializeComponent();
            foreach (string fileName in General.GetAllWaterFileNames())
            {
                comboBox1.Items.Add(fileName);
            }
            if (comboBox1.Items.Count == 0)
            {
                button1.Enabled = false;
            }
            else
            {
                button1.Enabled = true;
                comboBox1.SelectedItem = comboBox1.Items[comboBox1.Items.Count - 1];//可选框的默认选择：最新的一个文件
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.Visible = true;
            string path = General.GetWaterDir() + comboBox1.SelectedItem ?? "".ToString();
            if (File.Exists(path))
            {
                dataGridView1.DataSource = CreateDataSet(path);
                dataGridView1.Sort(dataGridView1.Columns[1], ListSortDirection.Ascending);
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Point poi = e.RowBounds.Location;
            Rectangle rect = new Rectangle(poi.X, poi.Y, dataGridView1.RowHeadersWidth, e.RowBounds.Height);
            DataGridViewCellStyle cs = dataGridView1.RowsDefaultCellStyle;
            TextFormatFlags tff = TextFormatFlags.VerticalCenter | TextFormatFlags.Right;
            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), cs.Font, rect, cs.ForeColor, tff);

        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex >= dataGridView1.Rows.Count - 1) return;
            Color oldForeColor = new Color();
            Color oldBackColor = new Color();
            var row = dataGridView1.Rows[e.RowIndex];

            if (row == dataGridView1.CurrentRow)
            {
                if (row.DefaultCellStyle.ForeColor != Color.White)
                {
                    oldForeColor = row.DefaultCellStyle.ForeColor;
                    row.DefaultCellStyle.ForeColor = Color.White;
                }

                if (row.DefaultCellStyle.BackColor != Color.Blue)
                {
                    oldBackColor = row.DefaultCellStyle.BackColor;
                    row.DefaultCellStyle.BackColor = Color.Blue;
                }
            }
            else
            {
                row.DefaultCellStyle.ForeColor = oldForeColor;
                row.DefaultCellStyle.BackColor = oldBackColor;
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                dataGridView1.Rows[e.RowIndex].Selected = true;
                dataRowIndex = e.RowIndex;
                dataGridView1.CurrentCell = dataGridView1.Rows[dataRowIndex].Cells[0];
                contextMenuStrip1.Show(dataGridView1, e.Location);
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void 打印ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int columnCount = dataGridView1.ColumnCount;
            string[] dg = new string[columnCount];
            for (int i = 0; i < columnCount; i++)
            {
                dg[i] = Convert.ToString(dataGridView1.Rows[dataRowIndex].Cells[i].Value)??"";
            }
            Dictionary<string, string[]> dicFromSelectRow = new Dictionary<string, string[]>
            {
                { dg[1], General.UserString(dg[2], dg[3], dg[4], dg[5], dg[6], dg[7], dg[8], dg[9], dg[10], dg[11], dg[12], dg[13], dg[14]) }
            };
            Input iForm = new();
            iForm.StartPosition = StartPosition;
            iForm.PrintFromData(dicFromSelectRow, true);
            iForm.ShowDialog();
        }

        private DataTable CreateDataSet(string path)
        {
            DataSet ds = new DataSet("WPDataSet");
            DataTable dt = General.CreateEmptyDataTable();
            ds.Tables.Add(dt);
            List<User> a = FileReadWrite.ReadWaterData(path);
            foreach (User u in a)
            {
                DataRow dr = dt.NewRow();
                dr["序号"] = u.Userpid;
                dr["用户编号"] = u.UserCode;
                dr["用户名"] = u.UserName;
                dr["本月抄表"] = u.UserNow;
                dr["上月抄表"] = u.UserLast;
                dr["抄表用量"] = u.UserConsumption;
                dr["公摊损耗"] = u.UserWastage;
                dr["收费用量"] = u.UserTotal;
                dr["单价"] = u.UserPrice;
                dr["金额"] = u.UserReal;
                dr["实付金额"] = u.UserReal;
                dr["金额大写"] = u.UserRealchn;
                dr["备注"] = u.UserNote;
                dr["序列号"] = u.UserSerial;
                dr["抄表时间"] = u.GetTime;
                dt.Rows.Add(dr);
            }
            ds.AcceptChanges();
            label1.Text = "用户数" + dt.Rows.Count + "户，" + "总用水" + dt.AsEnumerable().Sum(row => row.Field<int>("收费用量")) + "吨，"
                          + "总金额" + dt.AsEnumerable().Sum(row => row.Field<double>("金额")) + "元";
            return ds.Tables[0];
        }
    }
}
