using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WaterPrintSystem
{
    public partial class Input : Form
    {
        int t = 1000;  //初始序列号
        int serialAdd = 0;  //序列号递增
        int p_id = 0;  //打印号
        static readonly string yearMonthDay = General.NowTimes();
        readonly string nowPath = General.GetWaterDir() + yearMonthDay.Substring(0, 6);//本次保存的文件路径
        Dictionary<string, string[]> preDataDic = new Dictionary<string, string[]>();
        Dictionary<string, string[]> nowDataDic = new Dictionary<string, string[]>();
        public Input()
        {
            InitializeComponent();
            nowDataDic = GetUserData(nowPath);  //在每次开始打印之前，本月记录是空的，但当第一次保存后，里面就有数据了
            tbdate.Text = yearMonthDay.Substring(0, 4) + "年" + General.ParseDate(yearMonthDay.Substring(4, 2)) + "月" +
                          General.ParseDate(yearMonthDay.Substring(6, 2)) + "日";
            label6.Text = General.ParseDate(yearMonthDay.Substring(4, 2)) + "月抄表";
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            switch (General.GetTimeMargin(tbcode.Text))
            {
                case 1:
                case 2:
                case 3:
                case 4:
                case 6:
                    if (int.Parse(General.ParseDate(yearMonthDay.Substring(4, 2))) % General.GetTimeMargin(tbcode.Text) == 0)
                    {
                        switch (BtnPrint.Text)
                        {
                            case "打印":
                                //PrintFromInput();
                                MessageBox.Show("打印");
                                ClearTextBox();
                                break;
                            case "打印并保存":
                                p_id++;
                                CreateDataTableAndInsert(nowPath);
                                nowDataDic = GetUserData(nowPath);
                                MessageBox.Show("打印并保存");
                                //PrintFromInput();
                                ClearTextBox();
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        MessageBox.Show("该用户本月不抄表！", BaseForm.AppTitle());
                    }
                    break;
                default:
                    break;
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private static Dictionary<string, string[]> GetUserData(string path)
        {
            Dictionary<string, string[]> dataDic = new Dictionary<string, string[]>();
            List<User> uData = FileReadWrite.ReadWaterData(path);
            if (uData != null)
            {
                foreach (User u in uData)
                {
                    dataDic.Add(u.UserCode,
                                General.UserString(u.UserName,
                                                  u.UserNow.ToString(),
                                                  u.UserLast.ToString(),
                                                  u.UserConsumption.ToString(),
                                                  u.UserWastage.ToString(),
                                                  u.UserPrice.ToString(),
                                                  u.UserTotal.ToString(),
                                                  u.UserAmount.ToString(),
                                                  u.UserReal.ToString(),
                                                  u.UserRealchn!,
                                                  u.UserSerial!,
                                                  u.UserNote ?? "",
                                                  u.GetTime!
                                )
                    );
                }
            }
            return dataDic;
        }

        private void TextBoxTextChanged()
        {
            int nowcopy = GetIntValue(tbnow.Text);
            int lastcopy = GetIntValue(tblast.Text);
            int consumption = nowcopy - lastcopy;
            tbconsumption.Text = consumption.ToString();
            int wastage = GetIntValue(tbwastage.Text);
            int total = consumption + wastage;
            tbtotal.Text = total.ToString();
            double price = General.ParseDouble(tbprice.Text);
            double amount = price * total;
            tbamount.Text = amount.ToString();
            tbreal.Text = tbamount.Text;
            if (amount > 0) { tbrealchn.Text = General.NumToChn(amount); }
            else { tbrealchn.Text = null; }
        }
        private void tbreal_TextChanged(object sender, EventArgs e)
        {
            double realValue = General.ParseDouble(tbreal.Text);
            if (realValue > 0) { tbrealchn.Text = General.NumToChn(realValue); }
            else { tbrealchn.Text = null; }
        }

        private void CreateDataTableAndInsert(string path)
        {
            User uh = new User()
            {
                Userpid = p_id,
                UserCode = tbcode.Text,
                UserName = tbname.Text,
                UserNow = GetIntValue(tbnow.Text),
                UserLast = GetIntValue(tblast.Text),
                UserConsumption = GetIntValue(tbconsumption.Text),
                UserWastage = GetIntValue(tbwastage.Text),
                UserPrice = General.ParseDouble(tbprice.Text),
                UserTotal = GetIntValue(tbtotal.Text),
                UserAmount = General.ParseDouble(tbamount.Text),
                UserReal = General.ParseDouble(tbreal.Text),
                UserRealchn = tbrealchn.Text,
                UserNote = tbnote.Text,
                UserSerial = tbserial.Text,
                GetTime = tbdate.Text
            };
            FileReadWrite.WriteWaterData(uh, path);
        }

        private int GetIntValue(string text)
        {
            return General.ParseInt(text);
        }

        private string GetSerial(Dictionary<string, string[]> dataDic)
        {
            string serial = string.Empty;
            Dictionary<string, string[]>.ValueCollection vc = dataDic.Values;
            if (vc.Count != 0)
            {
                string[] values = vc.LastOrDefault()!;
                serial = (string)values.GetValue(values.Length - 3)!;
            }
            return serial;
        }
        public void PrintFromData(Dictionary<string, string[]> dic, bool btnCloseState)
        {
            if (btnCloseState == true)
            {
                BtnClose.Visible = true;
            }
            BtnPrint.Text = "打印";
            Dictionary<string, string[]>.KeyCollection kc = dic.Keys;
            string key = string.Empty;
            if (kc.Count > 0) { key = kc.FirstOrDefault()!.ToString(); }
            tbcode.Text = key;
            tbname.Text = dic[key][0];
            tbnow.Text = dic[key][1];
            tblast.Text = dic[key][2];
            tbconsumption.Text = dic[key][3];
            tbwastage.Text = dic[key][4];
            tbprice.Text = dic[key][5];
            tbtotal.Text = dic[key][6];
            tbamount.Text = dic[key][7];
            tbreal.Text = dic[key][8];
            tbrealchn.Text = dic[key][9];
            tbserial.Text = dic[key][10];
            tbnote.Text = dic[key][11];
            tbdate.Text = dic[key][12];
            string oldSerial = GetSerial(dic);
            label6.Text = General.ParseDate(oldSerial.Substring(4, 2)) + "月抄表";
            label7.Text = General.ParseDate(General.PreTimes(key, oldSerial.Substring(0, 6)).Substring(4, 2)) + "月抄表";
        }

        private void ClearTextBox()
        {
            tbname.Text = null;
            tbnow.Text = null;
            tblast.Text = null;
            tbconsumption.Text = null;
            tbwastage.Text = null;
            tbprice.Text = BaseForm.Price().ToString();
            tbtotal.Text = null;
            tbamount.Text = null;
            tbreal.Text = null;
            tbrealchn.Text = null;
            tbnote.Text = null;
            tbserial.Text = null;
        }
        private void PrintContent(System.Drawing.Printing.PrintPageEventArgs e)
        {
            Brush b = Brushes.Black;
            Font f1 = new Font(new FontFamily("宋体"), 10);
            Font f2 = new Font(new FontFamily("宋体"), 14);

            e.Graphics.DrawString(BaseForm.WpTitle(), f2, b, 270, 50);
            e.Graphics.DrawString("抄表日期：" + tbdate.Text, f1, b, 520, 65);
            e.Graphics.DrawString("单据号：" + tbserial.Text, f1, b, 520, 90);
            e.Graphics.DrawString("户名  " + tbname.Text, f2, b, 50, 85);
            e.Graphics.DrawString("户号  " + tbcode.Text, f1, b, 270, 90);

            e.Graphics.DrawRectangle(new Pen(Color.Black, 2), new Rectangle(30, 110, 730, 205));

            e.Graphics.DrawString("收费项目", f1, b, 40, 120);
            e.Graphics.DrawString(label3.Text, f1, b, 150, 120);
            e.Graphics.DrawString(label4.Text, f1, b, 235, 120);
            e.Graphics.DrawString("抄表用量", f1, b, 320, 120);
            e.Graphics.DrawString("损耗/公摊", f1, b, 410, 120);
            e.Graphics.DrawString("收费用量", f1, b, 495, 120);
            e.Graphics.DrawString("单价", f1, b, 585, 120);
            e.Graphics.DrawString("合计", f1, b, 675, 120);

            e.Graphics.DrawLine(new Pen(Color.Black, 1), 30, 140, 760, 140);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 30, 170, 760, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 30, 250, 760, 250);

            e.Graphics.DrawString("水费", f1, b, 50, 150);
            e.Graphics.DrawString(tbnow.Text, f1, b, 155, 150);
            e.Graphics.DrawString(tblast.Text, f1, b, 255, 150);
            e.Graphics.DrawString(tbconsumption.Text, f1, b, 340, 150);
            e.Graphics.DrawString(tbwastage.Text, f1, b, 430, 150);
            e.Graphics.DrawString(tbtotal.Text, f1, b, 515, 150);
            e.Graphics.DrawString(tbprice.Text, f1, b, 585, 150);
            e.Graphics.DrawString(tbamount.Text, f1, b, 680, 150);

            e.Graphics.DrawLine(new Pen(Color.Black, 1), 115, 110, 115, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 220, 110, 220, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 310, 110, 310, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 400, 110, 400, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 485, 110, 485, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 565, 110, 565, 170);
            e.Graphics.DrawLine(new Pen(Color.Black, 1), 645, 110, 645, 170);

            e.Graphics.DrawString("应收金额：" + string.Format("{0:F2}", General.ParseDouble(tbamount.Text)), f1, b, 50, 190);
            e.Graphics.DrawString("实收金额：" + string.Format("{0:F2}", General.ParseDouble(tbreal.Text)) + "元", f2, b, 500, 200);
            e.Graphics.DrawString("备注：" + NoteString(tbnote.Text), f1, b, 50, 260);
            e.Graphics.DrawString("实收金额（大写）" + tbrealchn.Text, f1, b, 50, 220);
            e.Graphics.DrawString("抄表/收费：刘瑞勇", f2, b, 50, 330);
            e.Graphics.DrawString("电话 13637926316", f2, b, 260, 330);
            e.Graphics.DrawString("收费单位（盖章）", f2, b, 560, 330);
        }
        private void PrintFromInput()
        {
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("custom", 780, 365);
            printDocument1.Print();
        }
        private string NoteString(string s)
        {
            if (s.Length > 40) { s.Insert(40, "\n"); }
            return s;
        }
        private void tbcode_TextChanged(object sender, EventArgs e)
        {
            int state = 0;
            if (tbcode.Text.Length > BaseForm.CodeTextLength()) { state = 1; }
            if (tbcode.Text.Length == BaseForm.CodeTextLength()) { state = 0; }
            if (tbcode.Text.Length < BaseForm.CodeTextLength()) { state = -1; }
            switch (state)
            {
                case 1:
                    ClearTextBox();
                    MessageBox.Show($"请输入{BaseForm.CodeTextLength()}位数的用户编码", BaseForm.AppTitle());
                    break;
                case 0:
                    string serial = GetSerial(nowDataDic);
                    if (!string.IsNullOrEmpty(serial)) { serialAdd = GetIntValue(serial.Substring(6)); }
                    if (serialAdd == 0) { tbserial.Text = yearMonthDay.Substring(0, 6) + (t + 1).ToString(); }
                    else { tbserial.Text = yearMonthDay.Substring(0, 6) + (serialAdd + 1).ToString(); }
                    tbname.Text = General.GetNameByCode(tbcode.Text,out _)[0];

                    if (nowDataDic.ContainsKey(tbcode.Text))
                    {
                        Dictionary<string, string[]> printDic = new Dictionary<string, string[]>
                        {
                            {
                                tbcode.Text,
                                General.UserString(nowDataDic[tbcode.Text][0],
                                                  nowDataDic[tbcode.Text][1],
                                                  nowDataDic[tbcode.Text][2],
                                                  nowDataDic[tbcode.Text][3],
                                                  nowDataDic[tbcode.Text][4],
                                                  nowDataDic[tbcode.Text][5],
                                                  nowDataDic[tbcode.Text][6],
                                                  nowDataDic[tbcode.Text][7],
                                                  nowDataDic[tbcode.Text][8],
                                                  nowDataDic[tbcode.Text][9],
                                                  nowDataDic[tbcode.Text][10],
                                                  nowDataDic[tbcode.Text][11],
                                                  nowDataDic[tbcode.Text][12])
                            }
                        };
                        PrintFromData(printDic, false);
                    }
                    else
                    {
                        BtnPrint.Text = "打印并保存";
                        string pt = General.PreTimes(tbcode.Text, yearMonthDay);
                        label7.Text = General.ParseDate(pt.Substring(4, 2)) + "月抄表";
                        string prePath = General.GetWaterDir() + pt;//根据用户编码得到用户级别然后得到抄表间隔去寻找前一次保存的文件路径
                        preDataDic = GetUserData(prePath);
                        if (preDataDic.ContainsKey(tbcode.Text)) { tblast.Text = preDataDic[tbcode.Text][1]; }
                    }
                    break;
                case -1:
                    ClearTextBox();
                    break;
                default:
                    break;
            }

        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            PrintContent(e);
        }

        private void tbnow_TextChanged(object sender, EventArgs e)
        {
            TextBoxTextChanged();
        }

        private void tbcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            General.TextBoxKeyPress(e, out string warning);
            if (warning != string.Empty) { MessageBox.Show(warning, BaseForm.AppTitle()); }
        }

        private void tblast_TextChanged(object sender, EventArgs e)
        {
            TextBoxTextChanged();
        }

        private void tbwastage_TextChanged(object sender, EventArgs e)
        {
            TextBoxTextChanged();
        }


    }
}
