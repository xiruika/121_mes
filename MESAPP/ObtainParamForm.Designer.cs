namespace MESAPP
{
    partial class ObtainParamForm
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
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.llb_RecoverParam = new System.Windows.Forms.LinkLabel();
            this.btn_SetParam = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).BeginInit();
            this.panel_Main.SuspendLayout();
            this.panel_Caption.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.Size = new System.Drawing.Size(97, 14);
            this.lb_Title.Text = "下发参数界面";
            // 
            // panel_Main
            // 
            this.panel_Main.Controls.Add(this.llb_RecoverParam);
            this.panel_Main.Controls.Add(this.btn_SetParam);
            this.panel_Main.Controls.Add(this.propertyGrid1);
            this.panel_Main.Size = new System.Drawing.Size(447, 522);
            // 
            // panel_Caption
            // 
            this.panel_Caption.Size = new System.Drawing.Size(449, 35);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Top;
            this.propertyGrid1.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.propertyGrid1.Location = new System.Drawing.Point(3, 3);
            this.propertyGrid1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(441, 459);
            this.propertyGrid1.TabIndex = 1;
            // 
            // llb_RecoverParam
            // 
            this.llb_RecoverParam.AutoSize = true;
            this.llb_RecoverParam.Location = new System.Drawing.Point(316, 489);
            this.llb_RecoverParam.Name = "llb_RecoverParam";
            this.llb_RecoverParam.Size = new System.Drawing.Size(101, 12);
            this.llb_RecoverParam.TabIndex = 114;
            this.llb_RecoverParam.TabStop = true;
            this.llb_RecoverParam.Text = "恢复至初始化参数";
            this.llb_RecoverParam.Click += new System.EventHandler(this.llb_RecoverParam_Click);
            // 
            // btn_SetParam
            // 
            this.btn_SetParam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SetParam.Font = new System.Drawing.Font("黑体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btn_SetParam.Location = new System.Drawing.Point(144, 475);
            this.btn_SetParam.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_SetParam.Name = "btn_SetParam";
            this.btn_SetParam.Size = new System.Drawing.Size(158, 36);
            this.btn_SetParam.TabIndex = 113;
            this.btn_SetParam.Text = "参数下发";
            this.btn_SetParam.Click += new System.EventHandler(this.btn_SetParam_Click);
            // 
            // ObtainParamForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 563);
            this.Name = "ObtainParamForm";
            this.Text = "ObtainParamForm";
            ((System.ComponentModel.ISupportInitialize)(this.pb_Title)).EndInit();
            this.panel_Main.ResumeLayout(false);
            this.panel_Main.PerformLayout();
            this.panel_Caption.ResumeLayout(false);
            this.panel_Caption.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.LinkLabel llb_RecoverParam;
        private System.Windows.Forms.Button btn_SetParam;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
    }
}