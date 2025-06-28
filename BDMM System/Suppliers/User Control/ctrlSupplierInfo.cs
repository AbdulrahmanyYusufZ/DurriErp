using BDMM_Buisness;
using BDMMSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class ctrlSupplierInfo : UserControl
    {
        public ctrlSupplierInfo()
        {
            InitializeComponent();
        }

         private clsSupplier _Supplier;

        private Int16 _SupplierID = -1;

        public Int16 SupplierID
        {
            get { return _SupplierID; }
        }

        public clsSupplier SelectedSupplierInfo
        {
            get { return _Supplier; }
        }

        public void ResetEmployeeInfo()
        {
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtID.Text = "";
            txtSupplierType.Text = "";
            txtTotalDebt.Text = "";
            txtNote.Text = "";
            txtDateAdded.Text = "";
        }

        private void _FilSupplierInfo()
        {
            txtName.Text = _Supplier.PersonInfo.Name;
            if (_Supplier.PersonInfo.Address != null)
                txtAddress.Text = _Supplier.PersonInfo.Address;

            if (_Supplier.Note != null)
                txtNote.Text = _Supplier.Note;

            txtPhone.Text = _Supplier.PersonInfo.PhoneNumber;
            txtID.Text = _Supplier.SupplierID.ToString();
            txtSupplierType.Text = _Supplier.SupplierTypeInfo.Name;

            txtTotalDebt.Text = _Supplier.TotalDebt.ToString();



            txtDateAdded.Text = clsFormat.DateToShort(_Supplier.PersonInfo.DateAdded);
        }


        public void LoadSupplierInfo(Int16 SupplierID)
        {
            _Supplier = clsSupplier.Find(SupplierID);
            if (_Supplier == null)
            {
                ResetEmployeeInfo();
                MessageBox.Show($"معرف المورد {SupplierID} غير صحيح ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FilSupplierInfo();
        }
    } 
}