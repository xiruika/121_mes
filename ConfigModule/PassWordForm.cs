using CustomControl;
using DataSet;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConfigModule
{
    public partial class PassWordForm : CustomForm
    {
        public PassWordForm()
        {
            InitializeComponent();

            PassWord = DateTime.Now.ToString("HHmmyyyyMMdd");
        }

        private string PassWord = "config";

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string password = tb_PassWord.Text.Trim();
            if (PassWord == password)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("输入的密码有误!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tb_PassWord.Focus();
                tb_PassWord.SelectAll();
            }
        }

        private void btn_Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tb_PassWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                btn_Login_Click(null, null);
            }
        }
    }
}
