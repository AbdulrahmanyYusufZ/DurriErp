using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

public class BaseForm : Form
{
    public BaseForm()
    {
        // يجعل كل الفورمز مرنة مع DPI
        this.AutoScaleMode = AutoScaleMode.Dpi;

        // طبّق التنسيقات بعد اكتمال تحميل الفورم
        this.Load += (s, e) => ApplyStyleToControls(this);
    }

    protected static void ApplyStyleToControls(Control parent)
    {
        foreach (Control ctrl in parent.Controls)
        {
            if (ctrl is DataGridView dgv)
            {
                dgv.DefaultCellStyle.Font = new Font("Tahoma", 10);
                dgv.RowTemplate.Height = 28;

                // اجعل الأعمدة تتمدّد تلقائياً (إلا المجمّدة)
                bool hasFrozen = dgv.Columns.Cast<DataGridViewColumn>().Any(c => c.Frozen);
                if (!hasFrozen) dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                foreach (DataGridViewColumn col in dgv.Columns)
                    if (!col.Frozen) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
            else if (ctrl is TextBox txt)
            {
                if (!txt.ReadOnly)
                {
                    txt.BorderStyle = BorderStyle.Fixed3D;
                    txt.Multiline = false;
                }
            }

            if (ctrl.HasChildren) ApplyStyleToControls(ctrl);
        }
    }
}
