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

namespace LoginModule
{
    public partial class FormLogin : CustomForm
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            cb_User.Items.Clear();
            for (int i = 0; i < (int)EUserLevel.E_None; i++)
            {
                cb_User.Items.Add(LoginHelper.Instance.UserName[i]);
            }
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            string oldName = LoginHelper.Instance.UserName[(int)LoginHelper.Instance.User];

            if (cb_User.Text == "")
            {
                MessageBox.Show("用户名不能为空！", "提示");
                return;
            }

            string user = cb_User.Text;
            bool ret = LoginHelper.Instance.VerifyUser(user);
            if (!ret)
            {
                MessageBox.Show("用户名不存在！", "提示");
                cb_User.Text = "";
                cb_User.Focus();
                return;
            }

            string password = tb_PassWord.Text;
            ret = LoginHelper.Instance.VerifyPassWord(user, password);
            if (!ret)
            {
                MessageBox.Show("用户密码不正确！", "提示");
                tb_PassWord.Text = "";
                tb_PassWord.Focus();
                return;
            }

            btn_Quit.PerformClick();
        }

        private void btn_Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ll_Reset_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var form = (FormResetPs)Application.OpenForms[nameof(FormResetPs)];
            if (form == null)
            {
                FormResetPs dlg = new FormResetPs();
                dlg.FormClosed += new FormClosedEventHandler((sender1, e1) =>
                {
                    this.Show();
                });
                dlg.Show();
            }

            this.Hide();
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
