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
    public partial class MDIParent1 : Form
    {
        //private int childFormNumber = 0;

        public MDIParent1()
        {
            InitializeComponent();
            FormHandle(new Input());
            this.Text = BaseForm.AppTitle();
        }

        private void 录入ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHandle(new Input());
        }

        private void 月份查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHandle(new QueryForm());
        }

        private void 用户查询ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHandle(new UserForm());
        }

        private void 基础信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHandle(new BaseForm());
        }
        private void 用户信息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHandle(new UserInfoForm());
        }
        private void 关于ToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void FormHandle(Form form)
        {
            form.MdiParent = this;
            form.Size = this.ClientSize;
            form.Dock = DockStyle.Fill;
            form.StartPosition = this.StartPosition;
            if (this.MdiChildren.Length > 0)
            {
                if (this.MdiChildren.FirstOrDefault() is Form f && !f.Equals(form))
                {
                    f.Close();
                }
            }
            form.Show();
        }


    }
}
