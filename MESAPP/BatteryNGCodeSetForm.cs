using DataSet;
using Enity;
using MesMoudle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESAPP
{
    public partial class BatteryNGCodeSetForm : CustomControl.CustomForm
    {
        public BatteryNGCodeSetForm()
        {
            InitializeComponent();
        }

        private void BatteryNGCodeSetForm_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            for (int i = 0; i < MesParam.Instance.BatteryNGTypeList.Count; i++)
            {
                dataGridView1.Rows.Add(MesParam.Instance.BatteryNGTypeList[i].id,
                                       MesParam.Instance.BatteryNGTypeList[i].NGCode,
                                       MesParam.Instance.BatteryNGTypeList[i].NGInfo);
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            MesParam.Instance.BatteryNGTypeList.Clear();

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                if (int.TryParse(dataGridView1.Rows[i].Cells[0].Value.ToString(), out int id))
                {
                    MesParam.Instance.BatteryNGTypeList.Add((id, dataGridView1.Rows[i].Cells[1].Value.ToString(),
                                                                 dataGridView1.Rows[i].Cells[2].Value.ToString()));
                }
            }

            if (MesParam.Instance.SaveParam())
            {
                MessageBox.Show("保存成功！", "提示");

                dataGridView1.Rows.Clear();

                for (int i = 0; i < MesParam.Instance.BatteryNGTypeList.Count; i++)
                {
                    dataGridView1.Rows.Add(MesParam.Instance.BatteryNGTypeList[i].id,
                                           MesParam.Instance.BatteryNGTypeList[i].NGCode,
                                           MesParam.Instance.BatteryNGTypeList[i].NGInfo);
                }
            }
            else
                MessageBox.Show("保存失败！", "提示");
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)  // 确保不是列头
            {
                int rowIndex = e.RowIndex;

                tb_ID.Text = dataGridView1.Rows[rowIndex].Cells[0].Value.ToString();
                tb_NGCode.Text = dataGridView1.Rows[rowIndex].Cells[1].Value.ToString();
                tb_NGInfo.Text = dataGridView1.Rows[rowIndex].Cells[2].Value.ToString();
            }
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tb_ID.Text.Trim()))
            {
                MessageBox.Show("添加失败：ID为空！", "提示");
                return;
            }

            if (int.TryParse(tb_ID.Text.Trim(), out int id))
            {
                string ngCode = tb_NGCode.Text.Trim();
                string ngInfo = tb_NGInfo.Text.Trim();

                if (string.IsNullOrEmpty(ngCode))
                {
                    MessageBox.Show("添加失败：NG编码为空！", "提示");
                    return;
                }

                if (string.IsNullOrEmpty(ngInfo))
                {
                    MessageBox.Show("添加失败：NG信息为空！", "提示");
                    return;
                }

                dataGridView1.Rows.Add(id, ngCode, ngInfo);
            }
            else
                MessageBox.Show("添加失败：ID不为纯数字！", "提示");
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int index = dataGridView1.SelectedRows[0].Index;
                dataGridView1.Rows.RemoveAt(index);
            }
            else
                MessageBox.Show("删除失败：未选中任意行！", "提示");
        }

        private void btn_Change_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (int.TryParse(tb_ID.Text.Trim(), out int id))
                {
                    string ngCode = tb_NGCode.Text.Trim();
                    string ngInfo = tb_NGInfo.Text.Trim();

                    if (string.IsNullOrEmpty(ngCode))
                    {
                        MessageBox.Show("修改失败：NG编码为空！", "提示");
                        return;
                    }

                    if (string.IsNullOrEmpty(ngInfo))
                    {
                        MessageBox.Show("修改失败：NG信息为空！", "提示");
                        return;
                    }

                    int index = dataGridView1.SelectedRows[0].Index;
                    dataGridView1.Rows[index].Cells[0].Value = id;
                    dataGridView1.Rows[index].Cells[1].Value = ngCode;
                    dataGridView1.Rows[index].Cells[2].Value = ngInfo;
                }
                else
                    MessageBox.Show("修改失败：ID不为纯数字！", "提示");
            }
            else
                MessageBox.Show("修改失败：未选中任意行！", "提示");
        }
    }
}
