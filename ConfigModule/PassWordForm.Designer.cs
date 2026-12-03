namespace ConfigModule
{
    partial class PassWordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PassWordForm));
            this.tb_PassWord = new System.Windows.Forms.TextBox();
            this.btn_Quit = new System.Windows.Forms.Button();
            this.btn_Login = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.lb_Pw = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).BeginInit();
            this.panel_Main.SuspendLayout();
            this.panel_Caption.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // pb_Title
            // 
            this.pb_Title.Image = global::ConfigModule.Properties.Resources.mima;
            // 
            // lb_Title
            // 
            this.lb_Title.Size = new System.Drawing.Size(67, 14);
            this.lb_Title.Text = "权限登录";
            // 
            // panel_Main
            // 
            this.panel_Main.Controls.Add(this.tb_PassWord);
            this.panel_Main.Controls.Add(this.btn_Quit);
            this.panel_Main.Controls.Add(this.btn_Login);
            this.panel_Main.Controls.Add(this.pictureBox2);
            this.panel_Main.Controls.Add(this.lb_Pw);
            this.panel_Main.Size = new System.Drawing.Size(320, 108);
            // 
            // panel_Caption
            // 
            this.panel_Caption.Size = new System.Drawing.Size(322, 35);
            // 
            // tb_PassWord
            // 
            this.tb_PassWord.Location = new System.Drawing.Point(107, 24);
            this.tb_PassWord.Name = "tb_PassWord";
            this.tb_PassWord.PasswordChar = '*';
            this.tb_PassWord.Size = new System.Drawing.Size(185, 21);
            this.tb_PassWord.TabIndex = 9;
            this.tb_PassWord.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tb_PassWord_KeyDown);
            // 
            // btn_Quit
            // 
            this.btn_Quit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_Quit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Quit.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Quit.Location = new System.Drawing.Point(201, 57);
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
            this.btn_Login.Location = new System.Drawing.Point(107, 57);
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
            this.pictureBox2.Image = global::ConfigModule.Properties.Resources.mima;
            this.pictureBox2.Location = new System.Drawing.Point(28, 24);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(20, 20);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 10;
            this.pictureBox2.TabStop = false;
            // 
            // lb_Pw
            // 
            this.lb_Pw.AutoSize = true;
            this.lb_Pw.Font = new System.Drawing.Font("黑体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lb_Pw.Location = new System.Drawing.Point(54, 28);
            this.lb_Pw.Name = "lb_Pw";
            this.lb_Pw.Size = new System.Drawing.Size(47, 12);
            this.lb_Pw.TabIndex = 6;
            this.lb_Pw.Text = "密 码：";
            // 
            // PassWordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(322, 149);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PassWordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormLogin";
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).EndInit();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            this.panel_Caption.ResumeLayout(false);
            this.panel_Caption.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TextBox tb_PassWord;
        private System.Windows.Forms.Button btn_Quit;
        private System.Windows.Forms.Button btn_Login;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lb_Pw;
    }
}