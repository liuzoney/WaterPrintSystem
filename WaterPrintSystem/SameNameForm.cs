using System;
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
    public partial class SameNameForm : Form
    {
        private int dataRowIndex = 0;  //记录数据视图左键行索引
        public string code = string.Empty;
        public delegate void SendCodeDelegate(string code);
        public required SendCodeDelegate SendCodeEvent;
        public required Dictionary<string, string[]> Usn { get; set; }

        //防止重复发送
        private bool codeSent = false;

        public SameNameForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SendCodeEvent?.Invoke(code);
            codeSent = true;
            Close();
        }

        private void SameNameForm_Load(object sender, EventArgs e)
        {
            string name = string.Empty;
            if (Usn != null)
            {
                foreach (KeyValuePair<string, string[]> kpv in Usn)
                {
                    name = kpv.Value[0];
                }
                label1.Text = $"你输入的用户名{name}有个{Usn.Count}同名，请选择：";  //
                dataGridView1.DataSource = General.CreateDataTable(Usn);
            }
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.RowIndex >= 0)
                {
                    dataGridView1.Rows[e.RowIndex].Selected = true;
                    dataRowIndex = e.RowIndex;
                    code = dataGridView1.Rows[dataRowIndex].Cells[0].Value?.ToString() ?? string.Empty;
                }
            }
        }

        private void SameNameForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // 如果用户未选择（code 为空），使用第一行第一列作为默认值
            if (string.IsNullOrEmpty(code))
            {
                if (dataGridView1.Rows.Count > 0 &&
                    dataGridView1.Rows[0].Cells.Count > 0 &&
                    dataGridView1.Rows[0].Cells[0].Value != null)
                {
                    code = dataGridView1.Rows[0].Cells[0].Value.ToString() ?? string.Empty;
                }
            }
            if (!codeSent)
            {
                //如果用户没有选择任何行而直接关闭窗口，就直接调用代理方法发送默认的code值（第一行第一列的值）
                SendCodeEvent?.Invoke(code);
                codeSent = true;
            }
        }

    }
}
