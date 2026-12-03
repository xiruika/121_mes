namespace LoginModule
{
    partial class FormResetPs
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
            this.tb_ConfirmPs = new System.Windows.Forms.TextBox();
            this.tb_NewPs = new System.Windows.Forms.TextBox();
            this.tb_PassWord = new System.Windows.Forms.TextBox();
            this.cb_User = new System.Windows.Forms.ComboBox();
            this.btn_Quit = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lb_Pw = new System.Windows.Forms.Label();
            this.lb_Name = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).BeginInit();
            this.panel_Main.SuspendLayout();
            this.panel_Caption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.Size = new System.Drawing.Size(67, 14);
            this.lb_Title.Text = "修改密码";
            // 
            // panel_Main
            // 
            this.panel_Main.Controls.Add(this.tb_ConfirmPs);
            this.panel_Main.Controls.Add(this.tb_NewPs);
            this.panel_Main.Controls.Add(this.tb_PassWord);
            this.panel_Main.Controls.Add(this.cb_User);
            this.panel_Main.Controls.Add(this.btn_Quit);
            this.panel_Main.Controls.Add(this.btn_Reset);
            this.panel_Main.Controls.Add(this.pictureBox4);
            this.panel_Main.Controls.Add(this.pictureBox3);
            this.panel_Main.Controls.Add(this.pictureBox2);
            this.panel_Main.Controls.Add(this.pictureBox1);
            this.panel_Main.Controls.Add(this.label2);
            this.panel_Main.Controls.Add(this.label1);
            this.panel_Main.Controls.Add(this.lb_Pw);
            this.panel_Main.Controls.Add(this.lb_Name);
            this.panel_Main.Size = new System.Drawing.Size(320, 152);
            // 
            // panel_Caption
            // 
            this.panel_Caption.Size = new System.Drawing.Size(320, 34);
            // 
            // tb_ConfirmPs
            // 
            this.tb_ConfirmPs.Location = new System.Drawing.Point(120, 89);
            this.tb_ConfirmPs.Name = "tb_ConfirmPs";
            this.tb_ConfirmPs.PasswordChar = '*';
            this.tb_ConfirmPs.Size = new System.Drawing.Size(178, 21);
            this.tb_ConfirmPs.TabIndex = 10;
            // 
            // tb_NewPs
            // 
            this.tb_NewPs.Location = new System.Drawing.Point(120, 62);
            this.tb_NewPs.Name = "tb_NewPs";
            this.tb_NewPs.PasswordChar = '*';
            this.tb_NewPs.Size = new System.Drawing.Size(178, 21);
            this.tb_NewPs.TabIndex = 11;
            // 
            // tb_PassWord
            // 
            this.tb_PassWord.Location = new System.Drawing.Point(120, 35);
            this.tb_PassWord.Name = "tb_PassWord";
            this.tb_PassWord.PasswordChar = '*';
            this.tb_PassWord.Size = new System.Drawing.Size(178, 21);
            this.tb_PassWord.TabIndex = 12;
            // 
            // cb_User
            // 
            this.cb_User.FormattingEnabled = true;
            this.cb_User.Location = new System.Drawing.Point(120, 9);
            this.cb_User.Name = "cb_User";
            this.cb_User.Size = new System.Drawing.Size(178, 20);
            this.cb_User.TabIndex = 9;
            // 
            // btn_Quit
            // 
            this.btn_Quit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Quit.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Quit.Location = new System.Drawing.Point(212, 118);
            this.btn_Quit.Name = "btn_Quit";
            this.btn_Quit.Size = new System.Drawing.Size(86, 25);
            this.btn_Quit.TabIndex = 17;
            this.btn_Quit.Text = "取消";
            this.btn_Quit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Quit.UseVisualStyleBackColor = true;
            this.btn_Quit.Click += new System.EventHandler(this.btn_Quit_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.Transparent;
            this.btn_Reset.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Reset.Location = new System.Drawing.Point(120, 118);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(86, 25);
            this.btn_Reset.TabIndex = 18;
            this.btn_Reset.Text = "修改密码";
            this.btn_Reset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::LoginModule.Properties.Resources.zaicishurumima;
            this.pictureBox4.Location = new System.Drawing.Point(22, 89);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(20, 20);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 13;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::LoginModule.Properties.Resources.xiugaimima_3;
            this.pictureBox3.Location = new System.Drawing.Point(22, 62);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(20, 20);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 14;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::LoginModule.Properties.Resources.xiugaimima_1;
            this.pictureBox2.Location = new System.Drawing.Point(22, 35);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(20, 20);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 15;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::LoginModule.Properties.Resources.yonghu;
            this.pictureBox1.Location = new System.Drawing.Point(22, 9);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(20, 20);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(48, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 12);
            this.label2.TabIndex = 5;
            this.label2.Text = "确认密码：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(48, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 12);
            this.label1.TabIndex = 6;
            this.label1.Text = "新 密 码：";
            // 
            // lb_Pw
            // 
            this.lb_Pw.AutoSize = true;
            this.lb_Pw.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_Pw.Location = new System.Drawing.Point(48, 39);
            this.lb_Pw.Name = "lb_Pw";
            this.lb_Pw.Size = new System.Drawing.Size(65, 12);
            this.lb_Pw.TabIndex = 7;
            this.lb_Pw.Text = "旧 密 码：";
            // 
            // lb_Name
            // 
            this.lb_Name.AutoSize = true;
            this.lb_Name.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_Name.Location = new System.Drawing.Point(48, 13);
            this.lb_Name.Name = "lb_Name";
            this.lb_Name.Size = new System.Drawing.Size(65, 12);
            this.lb_Name.TabIndex = 8;
            this.lb_Name.Text = "用 户 名：";
            // 
            // FormResetPs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(322, 192);
            this.Name = "FormResetPs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormResetPs";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FormResetPs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).EndInit();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            this.panel_Caption.ResumeLayout(false);
            this.panel_Caption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_ConfirmPs;
        private System.Windows.Forms.TextBox tb_NewPs;
        private System.Windows.Forms.TextBox tb_PassWord;
        private System.Windows.Forms.ComboBox cb_User;
        private System.Windows.Forms.Button btn_Quit;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lb_Pw;
        private System.Windows.Forms.Label lb_Name;
    }
}