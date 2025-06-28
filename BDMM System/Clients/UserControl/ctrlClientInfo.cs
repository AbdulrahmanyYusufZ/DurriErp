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
    public partial class ctrlClientInfo : UserControl
    {
        public ctrlClientInfo()
        {
            InitializeComponent();
        }
        private clsClient _Client;

        private int _ClientID = -1;

        public int ClientID
        {
            get { return _ClientID; }
        }

        public clsClient SelectedClientInfo
        {
            get { return _Client; }
        }

        public void ResetEmployeeInfo()
        {
            txtName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtID.Text = "";
            txtClientType.Text = "";
            txtDeservedAmount.Text = "";
            txtLimit.Text = "";
            txtNote.Text = "";
            txtDateAdded.Text = "";
        }

        private void _FillClientInfo()
        {
            txtName.Text = _Client.PersonInfo.Name;
            if (_Client.PersonInfo.Address != null)
                txtAddress.Text = _Client.PersonInfo.Address; 
            
            if (_Client.Note != null)
                txtNote.Text = _Client.Note;

            txtPhone.Text = _Client.PersonInfo.PhoneNumber;
            txtID.Text = _Client.ClientID.ToString();
            txtClientType.Text = _Client.ClientTypeInfo.Name;
      
            txtDeservedAmount.Text = _Client.DeservedAmount.ToString();

            txtLimit.Text = _Client.Limit.ToString();

            txtDateAdded.Text = clsFormat.DateToShort(_Client.PersonInfo.DateAdded);

        }


        public void LoadClientInfo(int ClientID)
        {
            _Client = clsClient.Find(ClientID);
            if (_Client == null)
            {
                ResetEmployeeInfo();
                MessageBox.Show($"معرف العميل {ClientID} غير صحيح ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _FillClientInfo();
        }


    }
}
