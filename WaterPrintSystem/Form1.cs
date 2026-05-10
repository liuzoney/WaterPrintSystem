using System.Collections;

namespace WaterPrintSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            User u1 = new()
            {
                UserConsumption = 5,
                UserCode = "1101",
                UserAmount = 100,
                UserLast = 5,
                UserLevel = "V1",
                UserName = "Œ‚«Ï÷–",
                UserSerial = "202612081002",
                GetTime = "2026-12-25"
            };
            FileReadWrite.DataWrite(u1, General.ConfigPath);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<User> o = FileReadWrite.DataRead(General.ConfigPath);
            foreach (User u in o) 
            { 
                textBox1.AppendText(u.UserName);
            }
        }
    }
}
