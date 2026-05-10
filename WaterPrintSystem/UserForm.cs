using System.Data;
using System.Text.RegularExpressions;
using NPOI.SS.UserModel;

namespace WaterPrintSystem
{
    public partial class UserForm : Form
    {
        string u_Code = string.Empty;
        string u_Name = string.Empty;
        Dictionary<string, string[]> queryDataDic = [];
        public UserForm()
        {
            InitializeComponent();
        }

        private void BtnQuery_Click(object sender, EventArgs e)
        {
            string inStr = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(inStr)) return;
            else
            {
                int state = -1;
                if (inStr.All(char.IsDigit)) { state = 1; }
                if (Regex.IsMatch(inStr, @"[\u4E00-\u9FFF]")) { state = 0; }
                switch (state)
                {
                    case 1:
                        u_Code = inStr;
                        u_Name = General.GetNameByCode(u_Code,out string? w)[0];
                        if (!string.IsNullOrEmpty(w))
                        {
                            MessageBox.Show(w, BaseForm.AppTitle());
                            return;
                        }
                        break;
                    case 0:
                        u_Name = inStr;
                        Dictionary<string, string[]> users = General.GetUserInfo(General.UserPath);
                        if (users.Any(p => p.Value.Contains(u_Name)))
                        {
                            Dictionary<string, string[]> getUserDic = [];
                            foreach (KeyValuePair<string, string[]> kpv in users)
                            {
                                if (kpv.Value[0] == u_Name)
                                {
                                    getUserDic.Add(kpv.Key, General.UserString(kpv.Value[0], kpv.Value[1], kpv.Value[2], kpv.Value[3]));
                                }
                            }
                            int getState = -1;
                            if (getUserDic.Count == 0) { getState = -1; }
                            if (getUserDic.Count == 1) { getState = 0; }
                            if (getUserDic.Count > 1) { getState = 1; }
                            switch (getState)
                            {
                                case -1:
                                    break;
                                case 0:
                                    foreach (KeyValuePair<string, string[]> kpv in getUserDic) { u_Code = kpv.Key; }
                                    break;
                                case 1:
                                    SameNameForm sf = new() { Usn = getUserDic, SendCodeEvent = GetSameNameFormData }; //在这里调用了代理方法后，u_code的值就是同名窗口里选定的值了
                                    sf.ShowDialog();
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                        {
                            MessageBox.Show("你输入的用户不存在\n请核对后重新输入用户编码或者用户名", BaseForm.AppTitle());
                            return;
                        }
                        break;
                    default:
                        break;
                }
                queryDataDic = GetQueryData(u_Code);
                if (queryDataDic.Count > 0)
                {
                    DataTable dt = General.CreateEmptyDataTable();
                    foreach (KeyValuePair<string, string[]> u in queryDataDic)
                    {
                        DataRow dr = dt.NewRow();
                        dr["序号"] = General.ParseInt(u.Key) + 1;
                        dr["用户编号"] = u.Value[0];
                        dr["用户名"] = u.Value[1];
                        dr["本月抄表"] = u.Value[2];
                        dr["上月抄表"] = u.Value[3];
                        dr["抄表用量"] = u.Value[4];
                        dr["公摊损耗"] = u.Value[5];
                        dr["收费用量"] = u.Value[6];
                        dr["单价"] = u.Value[7];
                        dr["金额"] = u.Value[8];
                        dr["实付金额"] = u.Value[9];
                        dr["金额大写"] = u.Value[10];
                        dr["序列号"] = u.Value[11];
                        dr["备注"] = u.Value[12];
                        dr["抄表时间"] = u.Value[13];
                        dt.Rows.Add(dr);
                    }
                    dataGridView1.DataSource = dt;
                    label2.Text = u_Name + "总用水：" + dt.AsEnumerable().Sum(row => row.Field<int>("收费用量")) + "吨，"
                              + "总金额：" + dt.AsEnumerable().Sum(row => row.Field<double>("实付金额")) + "元";
                    dataGridView1.Visible = true;
                }
                else
                {
                    MessageBox.Show("你输入的用户未产生交费记录，\n请核对后重新输入用户编码或者用户名", BaseForm.AppTitle());
                    label2.Text = string.Empty;
                    dataGridView1.DataSource = null;
                    dataGridView1.Visible = false;
                }
            }
        }

        private Dictionary<string, string[]> GetQueryData(string code)
        {
            Dictionary<string, string[]> dicQuery = new Dictionary<string, string[]>();
            if (code.Length == 0) {return dicQuery;}

            List<string> files = new List<string>();
            foreach (string fileName in General.GetAllWaterFileNames())
            {
                files.Add(General.GetWaterDir() + fileName);
            }
            for (int i = 0; i < files.Count; i++)
            {
                List<User> users = FileReadWrite.ReadWaterData(files[i]);
                for (int j = 0; j < users.Count; j++)
                {
                    User u = (User)users[j];
                    if (u.UserCode == code)
                    {
                        dicQuery.Add(i.ToString(), General.UserString(u.UserCode,
                                                                      u.UserName,
                                                                      u.UserNow.ToString(),
                                                                      u.UserLast.ToString(),
                                                                      u.UserConsumption.ToString(),
                                                                      u.UserWastage.ToString(),
                                                                      u.UserTotal.ToString(),
                                                                      u.UserPrice.ToString(),
                                                                      u.UserAmount.ToString(),
                                                                      u.UserReal.ToString(),
                                                                      u.UserRealchn ?? "",
                                                                      u.UserSerial ?? "",
                                                                      u.UserNote ?? "",
                                                                      u.GetTime ?? ""));
                        break;
                    }
                }
            }
            return dicQuery;
        }


        private void GetSameNameFormData(string code)
        {
            u_Code = code;

        }
        private void BtnOutExcel_Click(object sender, EventArgs e)
        {
            
            if (dataGridView1.DataSource != null)
            {
                saveFileDialog1.FileName = $"{u_Name}水费费用记录";
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    string path = saveFileDialog1.FileName;
                    FileReadWrite.WriteExcel(path, dataGridView1);
                }
            }
            else
            {
                MessageBox.Show("请先查询", BaseForm.AppTitle());
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.Visible = false;
            u_Code = string.Empty;
            label2.Text = string.Empty;
        }
    }
}
