namespace ConfigModule
{
    partial class ConfigForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.pl_Set = new System.Windows.Forms.Panel();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.btn_SaveCom = new System.Windows.Forms.Button();
            this.pb_DeleteAll = new System.Windows.Forms.PictureBox();
            this.pb_DeleteOne = new System.Windows.Forms.PictureBox();
            this.pb_MoveDown = new System.Windows.Forms.PictureBox();
            this.pb_MoveUp = new System.Windows.Forms.PictureBox();
            this.label23 = new System.Windows.Forms.Label();
            this.pb_AddComUnit = new System.Windows.Forms.PictureBox();
            this.treeView_FuncList = new System.Windows.Forms.TreeView();
            this.cb_ComPort = new System.Windows.Forms.ComboBox();
            this.pg_PlcInfo = new System.Windows.Forms.PropertyGrid();
            this.label22 = new System.Windows.Forms.Label();
            this.cb_SynSaveCom = new System.Windows.Forms.CheckBox();
            this.treeView_SelectFunc = new System.Windows.Forms.TreeView();
            this.label21 = new System.Windows.Forms.Label();
            this.pg_AddrInfo = new System.Windows.Forms.PropertyGrid();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pl_Header = new System.Windows.Forms.Panel();
            this.btn_Set = new System.Windows.Forms.Button();
            this.pl_Side = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).BeginInit();
            this.panel_Main.SuspendLayout();
            this.panel_Caption.SuspendLayout();
            this.pl_Set.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_DeleteAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_DeleteOne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_MoveDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_MoveUp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_AddComUnit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            this.pl_Header.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.Size = new System.Drawing.Size(67, 14);
            this.lb_Title.Text = "配置中心";
            // 
            // panel_Main
            // 
            this.panel_Main.Controls.Add(this.pl_Set);
            this.panel_Main.Controls.Add(this.pl_Header);
            this.panel_Main.Padding = new System.Windows.Forms.Padding(0);
            this.panel_Main.Size = new System.Drawing.Size(998, 549);
            // 
            // panel_Caption
            // 
            this.panel_Caption.Size = new System.Drawing.Size(1000, 35);
            // 
            // pl_Set
            // 
            this.pl_Set.Controls.Add(this.linkLabel1);
            this.pl_Set.Controls.Add(this.btn_SaveCom);
            this.pl_Set.Controls.Add(this.pb_DeleteAll);
            this.pl_Set.Controls.Add(this.pb_DeleteOne);
            this.pl_Set.Controls.Add(this.pb_MoveDown);
            this.pl_Set.Controls.Add(this.pb_MoveUp);
            this.pl_Set.Controls.Add(this.label23);
            this.pl_Set.Controls.Add(this.pb_AddComUnit);
            this.pl_Set.Controls.Add(this.treeView_FuncList);
            this.pl_Set.Controls.Add(this.cb_ComPort);
            this.pl_Set.Controls.Add(this.pg_PlcInfo);
            this.pl_Set.Controls.Add(this.label22);
            this.pl_Set.Controls.Add(this.cb_SynSaveCom);
            this.pl_Set.Controls.Add(this.treeView_SelectFunc);
            this.pl_Set.Controls.Add(this.label21);
            this.pl_Set.Controls.Add(this.pg_AddrInfo);
            this.pl_Set.Controls.Add(this.pictureBox7);
            this.pl_Set.Controls.Add(this.pictureBox6);
            this.pl_Set.Font = new System.Drawing.Font("微软雅黑", 7F);
            this.pl_Set.Location = new System.Drawing.Point(11, 42);
            this.pl_Set.Name = "pl_Set";
            this.pl_Set.Size = new System.Drawing.Size(976, 501);
            this.pl_Set.TabIndex = 46;
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("黑体", 9F);
            this.linkLabel1.Location = new System.Drawing.Point(680, 460);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(173, 12);
            this.linkLabel1.TabIndex = 52;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "配置信息保存后需重启才能生效";
            // 
            // btn_SaveCom
            // 
            this.btn_SaveCom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveCom.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btn_SaveCom.Location = new System.Drawing.Point(427, 449);
            this.btn_SaveCom.Name = "btn_SaveCom";
            this.btn_SaveCom.Size = new System.Drawing.Size(122, 35);
            this.btn_SaveCom.TabIndex = 51;
            this.btn_SaveCom.Text = "配置参数保存";
            this.btn_SaveCom.UseVisualStyleBackColor = true;
            this.btn_SaveCom.Click += new System.EventHandler(this.btn_SaveCom_Click);
            // 
            // pb_DeleteAll
            // 
            this.pb_DeleteAll.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_DeleteAll.Image = global::ConfigModule.Properties.Resources.GDelete32_B;
            this.pb_DeleteAll.Location = new System.Drawing.Point(606, 167);
            this.pb_DeleteAll.Name = "pb_DeleteAll";
            this.pb_DeleteAll.Size = new System.Drawing.Size(25, 25);
            this.pb_DeleteAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_DeleteAll.TabIndex = 47;
            this.pb_DeleteAll.TabStop = false;
            this.pb_DeleteAll.Click += new System.EventHandler(this.PictureBox_Click);
            this.pb_DeleteAll.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseDown);
            this.pb_DeleteAll.MouseEnter += new System.EventHandler(this.PictureBox_MouseEnter);
            this.pb_DeleteAll.MouseLeave += new System.EventHandler(this.PictureBox_MouseLeave);
            this.pb_DeleteAll.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseUp);
            // 
            // pb_DeleteOne
            // 
            this.pb_DeleteOne.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_DeleteOne.Image = global::ConfigModule.Properties.Resources.DeleteOne32_B;
            this.pb_DeleteOne.Location = new System.Drawing.Point(606, 136);
            this.pb_DeleteOne.Name = "pb_DeleteOne";
            this.pb_DeleteOne.Size = new System.Drawing.Size(25, 25);
            this.pb_DeleteOne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_DeleteOne.TabIndex = 48;
            this.pb_DeleteOne.TabStop = false;
            this.pb_DeleteOne.Click += new System.EventHandler(this.PictureBox_Click);
            this.pb_DeleteOne.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseDown);
            this.pb_DeleteOne.MouseEnter += new System.EventHandler(this.PictureBox_MouseEnter);
            this.pb_DeleteOne.MouseLeave += new System.EventHandler(this.PictureBox_MouseLeave);
            this.pb_DeleteOne.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseUp);
            // 
            // pb_MoveDown
            // 
            this.pb_MoveDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_MoveDown.Image = global::ConfigModule.Properties.Resources.ArrowD32_B;
            this.pb_MoveDown.Location = new System.Drawing.Point(606, 105);
            this.pb_MoveDown.Name = "pb_MoveDown";
            this.pb_MoveDown.Size = new System.Drawing.Size(25, 25);
            this.pb_MoveDown.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_MoveDown.TabIndex = 49;
            this.pb_MoveDown.TabStop = false;
            this.pb_MoveDown.Click += new System.EventHandler(this.PictureBox_Click);
            this.pb_MoveDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseDown);
            this.pb_MoveDown.MouseEnter += new System.EventHandler(this.PictureBox_MouseEnter);
            this.pb_MoveDown.MouseLeave += new System.EventHandler(this.PictureBox_MouseLeave);
            this.pb_MoveDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseUp);
            // 
            // pb_MoveUp
            // 
            this.pb_MoveUp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_MoveUp.Image = global::ConfigModule.Properties.Resources.ArrowU32_B;
            this.pb_MoveUp.Location = new System.Drawing.Point(606, 74);
            this.pb_MoveUp.Name = "pb_MoveUp";
            this.pb_MoveUp.Size = new System.Drawing.Size(25, 25);
            this.pb_MoveUp.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_MoveUp.TabIndex = 50;
            this.pb_MoveUp.TabStop = false;
            this.pb_MoveUp.Click += new System.EventHandler(this.PictureBox_Click);
            this.pb_MoveUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseDown);
            this.pb_MoveUp.MouseEnter += new System.EventHandler(this.PictureBox_MouseEnter);
            this.pb_MoveUp.MouseLeave += new System.EventHandler(this.PictureBox_MouseLeave);
            this.pb_MoveUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PictureBox_MouseUp);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label23.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label23.Location = new System.Drawing.Point(350, 264);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(128, 17);
            this.label23.TabIndex = 46;
            this.label23.Text = "可用的通讯模块列表：";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pb_AddComUnit
            // 
            this.pb_AddComUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_AddComUnit.Image = global::ConfigModule.Properties.Resources.DsArrowU32_B;
            this.pb_AddComUnit.Location = new System.Drawing.Point(606, 284);
            this.pb_AddComUnit.Name = "pb_AddComUnit";
            this.pb_AddComUnit.Size = new System.Drawing.Size(25, 25);
            this.pb_AddComUnit.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_AddComUnit.TabIndex = 45;
            this.pb_AddComUnit.TabStop = false;
            this.pb_AddComUnit.Click += new System.EventHandler(this.pb_AddComUnit_Click);
            // 
            // treeView_FuncList
            // 
            this.treeView_FuncList.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.treeView_FuncList.HideSelection = false;
            this.treeView_FuncList.Location = new System.Drawing.Point(350, 284);
            this.treeView_FuncList.Name = "treeView_FuncList";
            this.treeView_FuncList.Size = new System.Drawing.Size(250, 136);
            this.treeView_FuncList.TabIndex = 44;
            this.treeView_FuncList.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_FuncList_AfterSelect);
            // 
            // cb_ComPort
            // 
            this.cb_ComPort.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cb_ComPort.FormattingEnabled = true;
            this.cb_ComPort.Location = new System.Drawing.Point(111, 16);
            this.cb_ComPort.Name = "cb_ComPort";
            this.cb_ComPort.Size = new System.Drawing.Size(202, 25);
            this.cb_ComPort.TabIndex = 29;
            this.cb_ComPort.SelectedIndexChanged += new System.EventHandler(this.cb_ComPort_SelectedIndexChanged);
            // 
            // pg_PlcInfo
            // 
            this.pg_PlcInfo.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.pg_PlcInfo.Location = new System.Drawing.Point(23, 50);
            this.pg_PlcInfo.Name = "pg_PlcInfo";
            this.pg_PlcInfo.PropertySort = System.Windows.Forms.PropertySort.Categorized;
            this.pg_PlcInfo.Size = new System.Drawing.Size(290, 370);
            this.pg_PlcInfo.TabIndex = 30;
            this.pg_PlcInfo.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.pg_PlcInfo_PropertyValueChanged);
            // 
            // label22
            // 
            this.label22.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.Location = new System.Drawing.Point(19, 20);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(95, 16);
            this.label22.TabIndex = 28;
            this.label22.Text = "通讯端口选择：";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cb_SynSaveCom
            // 
            this.cb_SynSaveCom.AutoSize = true;
            this.cb_SynSaveCom.Checked = true;
            this.cb_SynSaveCom.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cb_SynSaveCom.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.cb_SynSaveCom.Location = new System.Drawing.Point(571, 456);
            this.cb_SynSaveCom.Name = "cb_SynSaveCom";
            this.cb_SynSaveCom.Size = new System.Drawing.Size(75, 21);
            this.cb_SynSaveCom.TabIndex = 43;
            this.cb_SynSaveCom.Text = "同步保存";
            this.cb_SynSaveCom.UseVisualStyleBackColor = true;
            // 
            // treeView_SelectFunc
            // 
            this.treeView_SelectFunc.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.treeView_SelectFunc.HideSelection = false;
            this.treeView_SelectFunc.Location = new System.Drawing.Point(350, 74);
            this.treeView_SelectFunc.Name = "treeView_SelectFunc";
            this.treeView_SelectFunc.Size = new System.Drawing.Size(250, 182);
            this.treeView_SelectFunc.TabIndex = 31;
            this.treeView_SelectFunc.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_SelectFunc_AfterSelect);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label21.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.label21.Location = new System.Drawing.Point(350, 53);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(140, 17);
            this.label21.TabIndex = 41;
            this.label21.Text = "当前通讯端口执行列表：";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pg_AddrInfo
            // 
            this.pg_AddrInfo.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.pg_AddrInfo.Location = new System.Drawing.Point(668, 50);
            this.pg_AddrInfo.Name = "pg_AddrInfo";
            this.pg_AddrInfo.Size = new System.Drawing.Size(290, 370);
            this.pg_AddrInfo.TabIndex = 32;
            this.pg_AddrInfo.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.pg_AddrInfo_PropertyValueChanged);
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = global::ConfigModule.Properties.Resources.dArrow_B;
            this.pictureBox7.Location = new System.Drawing.Point(637, 136);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(25, 25);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 38;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::ConfigModule.Properties.Resources.dArrow_B;
            this.pictureBox6.Location = new System.Drawing.Point(319, 136);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(25, 25);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 39;
            this.pictureBox6.TabStop = false;
            // 
            // pl_Header
            // 
            this.pl_Header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(80)))), ((int)(((byte)(102)))));
            this.pl_Header.Controls.Add(this.btn_Set);
            this.pl_Header.Controls.Add(this.pl_Side);
            this.pl_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.pl_Header.Location = new System.Drawing.Point(0, 0);
            this.pl_Header.Margin = new System.Windows.Forms.Padding(0);
            this.pl_Header.Name = "pl_Header";
            this.pl_Header.Size = new System.Drawing.Size(998, 35);
            this.pl_Header.TabIndex = 48;
            // 
            // btn_Set
            // 
            this.btn_Set.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(95)))), ((int)(((byte)(120)))));
            this.btn_Set.FlatAppearance.BorderSize = 0;
            this.btn_Set.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Set.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_Set.ForeColor = System.Drawing.Color.White;
            this.btn_Set.Location = new System.Drawing.Point(20, 5);
            this.btn_Set.Margin = new System.Windows.Forms.Padding(0);
            this.btn_Set.Name = "btn_Set";
            this.btn_Set.Size = new System.Drawing.Size(90, 30);
            this.btn_Set.TabIndex = 6;
            this.btn_Set.Tag = "5";
            this.btn_Set.Text = "通讯端口设置";
            this.btn_Set.UseVisualStyleBackColor = false;
            this.btn_Set.Click += new System.EventHandler(this.Button_Click);
            // 
            // pl_Side
            // 
            this.pl_Side.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(177)))), ((int)(((byte)(0)))));
            this.pl_Side.Location = new System.Drawing.Point(20, 2);
            this.pl_Side.Name = "pl_Side";
            this.pl_Side.Size = new System.Drawing.Size(90, 3);
            this.pl_Side.TabIndex = 1;
            // 
            // ConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.Name = "ConfigForm";
            this.Text = "ComSettingForm";
            this.Load += new System.EventHandler(this.ConfigForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).EndInit();
            this.panel_Main.ResumeLayout(false);
            this.panel_Caption.ResumeLayout(false);
            this.panel_Caption.PerformLayout();
            this.pl_Set.ResumeLayout(false);
            this.pl_Set.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pb_DeleteAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_DeleteOne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_MoveDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_MoveUp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pb_AddComUnit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            this.pl_Header.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pl_Set;
        private System.Windows.Forms.ComboBox cb_ComPort;
        private System.Windows.Forms.PropertyGrid pg_PlcInfo;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.CheckBox cb_SynSaveCom;
        private System.Windows.Forms.TreeView treeView_SelectFunc;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.PropertyGrid pg_AddrInfo;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Panel pl_Header;
        private System.Windows.Forms.Button btn_Set;
        private System.Windows.Forms.Panel pl_Side;
        private System.Windows.Forms.PictureBox pb_DeleteAll;
        private System.Windows.Forms.PictureBox pb_DeleteOne;
        private System.Windows.Forms.PictureBox pb_MoveDown;
        private System.Windows.Forms.PictureBox pb_MoveUp;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.PictureBox pb_AddComUnit;
        private System.Windows.Forms.TreeView treeView_FuncList;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.Button btn_SaveCom;
    }
}

