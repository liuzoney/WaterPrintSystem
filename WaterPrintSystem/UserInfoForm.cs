using System.ComponentModel;
using System.Data;

namespace WaterPrintSystem
{
    public partial class UserInfoForm : Form
    {
        Dictionary<string, string[]> userInfoDic = [];
        private int dataRowIndex = 0;  //用于记录右键在哪一行，准备进行删除
        string uPath = General.UserPath;
        public UserInfoForm()
        {
            InitializeComponent();
            label10.Text = $"请输入{BaseForm.CodeTextLength()}位数字的用户编码";
        }
        
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (tbUserCode.Text.Length != BaseForm.CodeTextLength() || tbLevel.Text.Length != 2)
            {
                MessageBox.Show("请按要求输入用户代码及用户级别", BaseForm.AppTitle());
                ClearTextBox();
                return;
            }
            switch (BtnAdd.Text)
            {
                case "保存":
                    userInfoDic.Add(tbUserCode.Text.Trim(),
                                General.UserString(tbUserName.Text.Trim(),
                                           tbLevel.Text.Trim().ToUpper(),
                                           tbTel.Text.Trim(),
                                           tbAddress.Text.Trim()));
                    FileReadWrite.WriteUserInfo(userInfoDic, uPath);
                    ClearTextBox();
                    LoadDataToDGV(uPath);
                    break;
                case "更改":
                    if (userInfoDic.ContainsKey(tbUserCode.Text))
                    {
                        string uKey = tbUserCode.Text.Trim();
                        userInfoDic[uKey][0] = tbUserName.Text.Trim();
                        userInfoDic[uKey][1] = tbLevel.Text.Trim().ToUpper();
                        userInfoDic[uKey][2] = tbTel.Text.Trim();
                        userInfoDic[uKey][3] = tbAddress.Text.Trim();
                        FileReadWrite.WriteUserInfo(userInfoDic, uPath);
                        ClearTextBox();
                        LoadDataToDGV(uPath);
                        ReplaceUserInfoFile(uPath,dataGridView1);
                    }
                    break;
                default:
                    break;
            }
        }

        private void BtnInXls_Click(object sender, EventArgs e)
        {
            string path = "C:\\Users\\Administrator\\Desktop\\用户名单.xlsx";
            DataTable dt = FileReadWrite.ReadExcel(path);
            dataGridView1.DataSource = dt;
            ReplaceUserInfoFile(uPath, dataGridView1);
        }

        private void BtnOutXls_Click(object sender, EventArgs e)
        {

        }

        private void tbUserCode_TextChanged(object sender, EventArgs e)
        {
            int state = 0;
            if (tbUserCode.Text.Length < BaseForm.CodeTextLength()) { state = -1; }
            if (tbUserCode.Text.Length == BaseForm.CodeTextLength()) { state = 0; }
            if (tbUserCode.Text.Length > BaseForm.CodeTextLength()) { state = 1; }
            switch (state)
            {
                case -1:
                    ClearTextBox();
                    break;
                case 0:
                    if (userInfoDic != null)
                    {
                        if (userInfoDic.ContainsKey(tbUserCode.Text))
                        {
                            BtnAdd.Text = "更改";
                            string[] uis = General.GetNameByCode(tbUserCode.Text, out _);
                            tbUserName.Text = uis[0];
                            tbLevel.Text = uis[1];
                            tbTel.Text = uis[2];
                            tbAddress.Text = uis[3];
                        }
                        else
                        {
                            BtnAdd.Text = "保存";
                        }
                    }
                    break;
                case 1:
                    MessageBox.Show($"请输入{BaseForm.CodeTextLength()}位数的用户编码", BaseForm.AppTitle());
                    tbUserCode.Text = string.Empty;
                    break;
            }
        }
       

        private void ClearTextBox()
        {
            tbUserName.Text = string.Empty;
            tbLevel.Text = string.Empty;
            tbTel.Text = string.Empty;
            tbAddress.Text = string.Empty;
        }

        private void LoadDataToDGV(string path)
        {
            if (!File.Exists(path)) return;
            dataGridView1.DataSource = GetDataSource(path);
            dataGridView1.Sort(dataGridView1.Columns[0], ListSortDirection.Ascending);
            label11.Text = $"用户数：{dataGridView1.RowCount}户";
        }

        private DataTable GetDataSource(string path)
        {
            DataTable dt = new DataTable("UserDataTable");
            userInfoDic = FileReadWrite.ReadUserInfo(path);
            if (userInfoDic != null){dt = General.CreateDataTable(userInfoDic);}
            return dt;
        }

        private void ReplaceUserInfoFile(string path,DataGridView dgv)
        {
            if (!File.Exists(path)) return;
            int rowCount = dgv.RowCount;
            int columnCount = dgv.ColumnCount;
            string[,] dataFromGridView = new string[rowCount, columnCount];
            Dictionary<string, string[]> inputDic = [];
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    dataFromGridView[i, j] = Convert.ToString(dgv.Rows[i].Cells[j].Value?.ToString() ?? "");
                }
            }

            for (int i = 0; i < rowCount; i++)
            {
                if (dataFromGridView[i, 0] != string.Empty)
                {
                    inputDic.Add(dataFromGridView[i, 0], General.UserString(dataFromGridView[i, 1], dataFromGridView[i, 2], dataFromGridView[i, 3], dataFromGridView[i, 4]));
                }
            }
            FileReadWrite.DelectFile(path);
            FileReadWrite.WriteUserInfo(inputDic, path);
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

        private void tbUserCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            General.TextBoxKeyPress(e, out string warning);
            if (warning != string.Empty) { MessageBox.Show(warning, BaseForm.AppTitle()); }
        }

        private void tbTel_KeyPress(object sender, KeyPressEventArgs e)
        {
            General.TextBoxKeyPress(e, out string warning);
            if (warning != string.Empty) { MessageBox.Show(warning, BaseForm.AppTitle()); }
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!dataGridView1.Rows[dataRowIndex].IsNewRow)
            {
                dataGridView1.Rows.RemoveAt(dataRowIndex);
                ReplaceUserInfoFile(uPath, dataGridView1);
            }
        }

        private void UserInfoForm_Load(object sender, EventArgs e)
        {
            LoadDataToDGV(uPath);
        }
    }
}
