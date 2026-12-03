using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MESAPP
{
    public partial class ObtainParamForm : CustomControl.CustomForm
    {
        public event Action<object, object> SaveEvent = null;
        public event Action<object, object> ExitEvent = null;

        public void OnSave(object e)
        {
            SaveEvent?.Invoke(this, e);
        }

        public void OnExit(object e)
        {
            ExitEvent?.Invoke(this, e);
        }

        public ObtainParamForm(object obj)
        {
            InitializeComponent();

            Param = CloneObj(obj);
            Clone = CloneObj(obj);

            propertyGrid1.SelectedObject = Param;
        }

        private object Param;
        private object Clone;

        private object CloneObj(object obj)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(ms, obj);
                ms.Position = 0;
                return bf.Deserialize(ms);
            }
        }

        private void btn_SetParam_Click(object sender, EventArgs e)
        {
            object obj = CloneObj(Param);
            OnSave(obj);

            MessageBox.Show("操作完成！", "提示");
        }

        private void llb_RecoverParam_Click(object sender, EventArgs e)
        {
            Param = CloneObj(Clone);
            propertyGrid1.SelectedObject = Param;
        }
    }
}
