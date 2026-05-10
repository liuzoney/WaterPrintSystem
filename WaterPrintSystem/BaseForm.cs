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
    public partial class BaseForm : Form
    {
        public BaseForm()
        {
            InitializeComponent();
        }

        private void BaseForm_Load(object sender, EventArgs e)
        {

        }
        public static string WpTitle() { return GetData()["单位名"] + "水费收款收据"; }
        public static string AppTitle() { return GetData()["单位名"] + "水费打印系统"; }

        public static int CodeTextLength() { return General.ParseInt(GetData()["编码长度"]); }
        public static double Price() { return General.ParseDouble(GetData()["单价"]); }

        private void button1_Click(object sender, EventArgs e)
        {
            if (tbTitle.Text == string.Empty || tbCodeLength.Text == string.Empty || tbPrice.Text == string.Empty)
            {
                MessageBox.Show("请务必输入完整", "提示");
            }
            Dictionary<string, string> configData = new Dictionary<string, string>
            {
                { "单位名", tbTitle.Text },
                { "编码长度", tbCodeLength.Text },
                { "单价", tbPrice.Text }
            };
            FileReadWrite.WriteBase(configData, General.ConfigPath);
        }

        private static Dictionary<string, string> GetData()
        {
            Dictionary<string, string>? dataDic = FileReadWrite.ReadBase(General.ConfigPath);
            if (dataDic == null)
            {
                dataDic = new Dictionary<string, string>
                {
                    { "单位名", "北京市" },
                    { "编码长度", "9" },
                    { "单价", "4.15" }
                };
            }
            return dataDic;
        }

        private void tbCodeLength_KeyPress(object sender, KeyPressEventArgs e)
        {
            General.TextBoxKeyPress(e, out string warning);
            if (warning != string.Empty){ MessageBox.Show(warning, AppTitle());}
        }

        private void tbPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!((e.KeyChar >= 48 && e.KeyChar <= 57) || e.KeyChar == '.' || e.KeyChar == 8))  //这些数字是ASCII编码
            {
                e.Handled = true;
                MessageBox.Show("只能输入整数或小数",AppTitle());
            }
        }
    }
}
