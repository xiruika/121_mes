using CustomControl;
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
    public partial class FormResetPs : CustomForm
    {
        public FormResetPs()
        {
            InitializeComponent();
        }

        private void FormResetPs_Load(object sender, EventArgs e)
        {
            cb_User.Items.Clear();
            for (int i = 0; i < (int)EUserLevel.E_None; i++)
            {
                cb_User.Items.Add(LoginHelper.Instance.UserName[i]);
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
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
            ret = LoginHelper.Instance.VerifyPassWord(user, password, false);
            if (!ret)
            {
                MessageBox.Show("用户密码不正确！", "提示");
                tb_PassWord.Text = "";
                tb_PassWord.Focus();
                return;
            }

            if (tb_NewPs.Text.Trim() != tb_ConfirmPs.Text.Trim())
            {
                MessageBox.Show("新密码与确认密码不一致！", "提示");
                tb_ConfirmPs.Text = "";
                tb_ConfirmPs.Focus();
                return;
            }

            string newps = tb_NewPs.Text;
            ret = LoginHelper.Instance.ResetPassWord(user, newps);

            if (ret)
            {
                MessageBox.Show("密码修改成功！", "提示");
            }
            else
            {
                MessageBox.Show("密码修改失败！", "提示");
            }

            btn_Quit.PerformClick();
        }

        private void btn_Quit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
