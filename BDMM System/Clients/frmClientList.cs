using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.Diagnostics;

namespace BDMM_System
{
    public partial class frmClientList : Form
    {
        public frmClientList()
        {
            InitializeComponent();
        }

        private DataTable _dtAllClients;

        private void _FillClientTypeInComboBox()
        {
            DataTable dtClientType = clsClientType.GetAllClientType();
            cbClientType.Items.Clear();
            cbClientType.Items.Add("الكل");
            foreach (DataRow row in dtClientType.Rows)
            {
                cbClientType.Items.Add(row["Name"]);
            }
            if (cbClientType.Items.Count > 0)
                cbClientType.SelectedIndex = 0;
        }
        private async Task _RefreshClientListByPage()
        {
            _dtAllClients = clsClient.GetAllClientByPage(_PageNumber);
            dgvClients.DataSource = _dtAllClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
            // Client Type

            _FillClientTypeInComboBox();
            cbFilterBy.SelectedIndex = 0;
        }

        private async Task _RefreshClientList()
        {
            _dtAllClients = clsClient.GetAllClient();
            dgvClients.DataSource = _dtAllClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();

            // Client Type
            _FillClientTypeInComboBox();

            cbFilterBy.SelectedIndex = 0;
        }


        private void frmClientList_Load(object sender, EventArgs e)
        {
            cbPageOrAll.SelectedIndex = 0;
            //Thread t2 = new Thread(() =>
            //{
            //    this.Invoke(new Action(() => _RefreshClientList()));
            //});
            //t2.Start();

            //   if (dgvClients.RowCount > 0)
            {
                dgvClients.Columns[0].HeaderText = "ID";
                dgvClients.Columns[0].Width = 90;

                dgvClients.Columns[1].HeaderText = "اسم العميل";
                dgvClients.Columns[1].Width = 300;

                dgvClients.Columns[2].HeaderText = "المبلغ المستحق";
                dgvClients.Columns[2].Width = 200;

                dgvClients.Columns[3].HeaderText = "فئة العميل";
                dgvClients.Columns[3].Width = 130;

                dgvClients.Columns[4].HeaderText = "رقم التليفون";
                dgvClients.Columns[4].Width = 200;

                dgvClients.Columns[5].HeaderText = "حد الاخذ بالاجل";
                dgvClients.Columns[5].Width = 200;


                dgvClients.Columns[6].HeaderText = "تصنيف العميل";
                dgvClients.Columns[6].Width = 133;
                clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            }
             

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            txtPageNumber.Visible = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "تصنيف العميل")
            {
                txtFilterValue.Visible = false;
                cbClientType.Visible = true;
                return;
            }
            cbClientType.Visible = false;
            cbClientType.SelectedIndex = 0;
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();
            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientID");
                    break;

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

              

                case "رقم التليفون":
                    FilterColumn.Clear();
                    FilterColumn.Append("PhoneNumber");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "ClientID")
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID" || cbFilterBy.Text == "رقم التليفون")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolcmEditClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;
            if (clsClient.IsClientExsis((int)dgvClients.CurrentRow.Cells[0].Value))
            {
                frmAddEditClient frm = new frmAddEditClient((int)dgvClients.CurrentRow.Cells[0].Value);
                frm.ShowDialog();

                if (cbPageOrAll.SelectedIndex == 0)
                    _RefreshClientListByPage();
                else
                    _RefreshClientList();
            }

        }

        private void ToolAddClient_Click(object sender, EventArgs e)
        {
            frmAddEditClient frmAddEditClient = new frmAddEditClient();
            frmAddEditClient.ShowDialog();
            if (cbPageOrAll.SelectedIndex == 0)
                _RefreshClientListByPage();
            else
                _RefreshClientList();
        }

        private void ToolDeleteClient_Click(object sender, EventArgs e)
        {
             if (dgvClients.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف العميل [" + dgvClients.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف العميل [" + dgvClients.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsClient.DeleteClient((int)dgvClients.CurrentRow.Cells[0].Value))
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task Task1 = _RefreshClientListByPage();
                        }
                        else
                        {
                            Task Task1 = _RefreshClientList();
                        }
                        MessageBox.Show("تم حذف العميل بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                        MessageBox.Show("لم يتم حذف العميل", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
               
            }
        }

        private void cbClientType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbClientType.Text == "الكل")
            {
                _dtAllClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            }
            else
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Type", cbClientType.Text.Trim());
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            }
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            if (clsClient.IsClientExsis((int)dgvClients.CurrentRow.Cells[0].Value))
            {
                frmShowClientInfo frm = new frmShowClientInfo((int)dgvClients.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }

        private void dgvClients_DoubleClick(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            if (clsClient.IsClientExsis((int)dgvClients.CurrentRow.Cells[0].Value))
            {
                frmShowClientInfo frm = new frmShowClientInfo((int)dgvClients.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }


        short _PageNumber = 1;
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshClientListByPage();

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count >= 15)
            {
                _PageNumber++;

                _RefreshClientListByPage();
            }
        }
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                Task task1 = _RefreshClientListByPage();
            }
            else
            {
                Task Task1 = _RefreshClientList();
                _Disable_EnablePage(false);
            }
        }

        private void ToolClientListDeleted_Click(object sender, EventArgs e)
        {
            frmrecoveryClients frm = new frmrecoveryClients();
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged(null, null);
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32( ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
             
            if (dgvClients.Rows.Count == 0)
                return;

            frmHistoryOfSalesToTheClient frm = new frmHistoryOfSalesToTheClient((int)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolClientPurchases_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvClients.Rows.Count == 0)
                return;

            frmListClientsPurchasesProducts frm = new frmListClientsPurchasesProducts((int)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            
        }

        private void ToolcmCustomerAccountStatementByDetails_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }

            if (dgvClients.Rows.Count == 0)
                return;

            frmCustomerAccountStatementByDetails frm = new frmCustomerAccountStatementByDetails((int)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
 
        private void dgvClients_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            if (clsClient.IsClientExsis((int)dgvClients.CurrentRow.Cells[0].Value))
            {
                frmShowClientInfo frm = new frmShowClientInfo((int)dgvClients.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }



     

    }
}