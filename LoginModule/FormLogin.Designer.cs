namespace LoginModule
{
    partial class FormLogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tb_PassWord = new System.Windows.Forms.TextBox();
            this.cb_User = new System.Windows.Forms.ComboBox();
            this.ll_Reset = new System.Windows.Forms.LinkLabel();
            this.btn_Quit = new System.Windows.Forms.Button();
            this.btn_Login = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lb_Pw = new System.Windows.Forms.Label();
            this.lb_Name = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).BeginInit();
            this.panel_Main.SuspendLayout();
            this.panel_Caption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.Size = new System.Drawing.Size(67, 14);
            this.lb_Title.Text = "用户登录";
            // 
            // panel_Main
            // 
            this.panel_Main.Controls.Add(this.tb_PassWord);
            this.panel_Main.Controls.Add(this.cb_User);
            this.panel_Main.Controls.Add(this.ll_Reset);
            this.panel_Main.Controls.Add(this.btn_Quit);
            this.panel_Main.Controls.Add(this.btn_Login);
            this.panel_Main.Controls.Add(this.pictureBox2);
            this.panel_Main.Controls.Add(this.pictureBox1);
            this.panel_Main.Controls.Add(this.lb_Pw);
            this.panel_Main.Controls.Add(this.lb_Name);
            this.panel_Main.Size = new System.Drawing.Size(320, 152);
            // 
            // panel_Caption
            // 
            this.panel_Caption.Size = new System.Drawing.Size(320, 34);
            // 
            // tb_PassWord
            // 
            this.tb_PassWord.Location = new System.Drawing.Point(107, 50);
            this.tb_PassWord.Name = "tb_PassWord";
            this.tb_PassWord.PasswordChar = '*';
            this.tb_PassWord.Size = new System.Drawing.Size(185, 21);
            this.tb_PassWord.TabIndex = 9;
            this.tb_PassWord.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tb_PassWord_KeyDown);
            // 
            // cb_User
            // 
            this.cb_User.FormattingEnabled = true;
            this.cb_User.Location = new System.Drawing.Point(107, 21);
            this.cb_User.Name = "cb_User";
            this.cb_User.Size = new System.Drawing.Size(185, 20);
            this.cb_User.TabIndex = 8;
            // 
            // ll_Reset
            // 
            this.ll_Reset.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ll_Reset.Image = global::LoginModule.Properties.Resources.xiugaimima;
            this.ll_Reset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ll_Reset.Location = new System.Drawing.Point(105, 76);
            this.ll_Reset.Name = "ll_Reset";
            this.ll_Reset.Size = new System.Drawing.Size(80, 21);
            this.ll_Reset.TabIndex = 14;
            this.ll_Reset.TabStop = true;
            this.ll_Reset.Text = "更改密码";
            this.ll_Reset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ll_Reset.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.ll_Reset_LinkClicked);
            // 
            // btn_Quit
            // 
            this.btn_Quit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Quit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Quit.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Quit.Location = new System.Drawing.Point(201, 104);
            this.btn_Quit.Name = "btn_Quit";
            this.btn_Quit.Size = new System.Drawing.Size(91, 25);
            this.btn_Quit.TabIndex = 12;
            this.btn_Quit.Text = "取消";
            this.btn_Quit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Quit.UseVisualStyleBackColor = true;
            this.btn_Quit.Click += new System.EventHandler(this.btn_Quit_Click);
            // 
            // btn_Login
            // 
            this.btn_Login.BackColor = System.Drawing.Color.Transparent;
            this.btn_Login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Login.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Login.Location = new System.Drawing.Point(107, 104);
            this.btn_Login.Name = "btn_Login";
            this.btn_Login.Size = new System.Drawing.Size(91, 25);
            this.btn_Login.TabIndex = 13;
            this.btn_Login.Text = "登录";
            this.btn_Login.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Login.UseVisualStyleBackColor = false;
            this.btn_Login.Click += new System.EventHandler(this.btn_Login_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::LoginModule.Properties.Resources.mima;
            this.pictureBox2.Location = new System.Drawing.Point(28, 50);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(20, 20);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoginModule.Properties.Resources.geren;
            this.pictureBox1.Location = new System.Drawing.Point(28, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 20);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // lb_Pw
            // 
            this.lb_Pw.AutoSize = true;
            this.lb_Pw.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_Pw.Location = new System.Drawing.Point(54, 54);
            this.lb_Pw.Name = "lb_Pw";
            this.lb_Pw.Size = new System.Drawing.Size(47, 12);
            this.lb_Pw.TabIndex = 6;
            this.lb_Pw.Text = "密 码：";
            // 
            // lb_Name
            // 
            this.lb_Name.AutoSize = true;
            this.lb_Name.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_Name.Location = new System.Drawing.Point(54, 25);
            this.lb_Name.Name = "lb_Name";
            this.lb_Name.Size = new System.Drawing.Size(47, 12);
            this.lb_Name.TabIndex = 7;
            this.lb_Name.Text = "用 户：";
            // 
            // FormLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(322, 192);
            this.Name = "FormLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormLogin";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormLogin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).EndInit();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            this.panel_Caption.ResumeLayout(false);
            this.panel_Caption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_PassWord;
        private System.Windows.Forms.ComboBox cb_User;
        private System.Windows.Forms.LinkLabel ll_Reset;
        private System.Windows.Forms.Button btn_Quit;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lb_Pw;
        private System.Windows.Forms.Label lb_Name;
    }
}