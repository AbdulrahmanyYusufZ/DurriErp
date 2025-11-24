using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class BaseForm : Form
{
    public BaseForm()
    {
 
    }

    private void BaseForm_Load(object sender, EventArgs e)
    {
 

        ApplyStyleToControls(this);
    }

    private void ApplyStyleToControls(Control parent)
    {
        foreach (Control ctrl in parent.Controls)
        {
            if (ctrl is DataGridView dgv)
            {
                dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgv.RowTemplate.Height = 28;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }

            if (ctrl.HasChildren)
                ApplyStyleToControls(ctrl);
        }
    }
}
