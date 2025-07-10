using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using ClosedXML.Excel;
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
    public partial class frmImportFromExcel : Form
    {
        public frmImportFromExcel()
        {
            InitializeComponent();
        }


        short Index = 1;

        // Clients

        clsClient _Client = new clsClient();
        private bool _HandleNameForAddNewMode(string Name)
        {
            if (clsEmployee.IsEmployeeExistsByName(Name) && clsSupplier.IsSupplierExistsByName(Name))
            {
                if (MessageBox.Show($" يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟ عند {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show($" يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟ عند {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsEmployee.IsEmployeeExistsByName(Name))
            {
                if (MessageBox.Show($"يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟ عند {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show($"يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟ عند {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsSupplier.IsSupplierExistsByName(Name))
            {
                if (MessageBox.Show($"يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟ عند {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show($"يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟ عند  {Name}", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            return true;
        }

        private bool _HandleNameAndPhoneIfWasExsistsForAddNew(string Name , string Phone, string Address)
        {
            if (clsClient.IsClientExistsByName(Name))
            {
                MessageBox.Show($"هذا الشخص موجود بالفعل, الرجاء ادخال اسم اخر , عند {Name}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!_HandleNameForAddNewMode(Name))
                return false;



            if ((clsPerson.IsPhoneNumberExists(Phone) == true) && (Phone != clsPerson.GetNumberByName(Name)))
            {
                MessageBox.Show($"رقم الهاتف هذا موجود بالفعل,  عند {Name}  ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (Phone != clsPerson.GetNumberByName(Name))
            {
                MessageBox.Show("رقم الهاتف الذي ادخلته غير مطابق للرقم الذي لدينا في النظام , تم تعديل الرقم");
            }
            if (Address != clsPerson.GetAddressByName(Name))
            {
                MessageBox.Show("العنوان الذي ادخلته غير مطابق للعنوان الذي لدينا في النظام , تم تعديل العنوان");
            }


            return true;
        }
        private bool _IsSkipValidationForClient(DataTable dt)
        {
            Index = 1;

            foreach (DataRow item in dt.Rows)
            {
               
                if (item[0].ToString().Trim() == "" || item[1].ToString().Trim() == "" || item[2].ToString().Trim() == "" || item[3].ToString().Trim() == "" || item[4].ToString().Trim() == "" || item[5].ToString().Trim() == "")
                {
                  //  MessageBox.Show($" يرجى ملء البيانات , الخطأ في الصف {item}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    MessageBox.Show($" يرجى ملء البيانات , الخطأ في الصف رقم {Index}  ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (item[0].ToString().Length < 3)
                {
                    MessageBox.Show("الاسم قصير جدا, الخطأ في الصف رقم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (item[5].ToString().Length < 10)
                {
                    MessageBox.Show($"الرقم قصير , الخطأ في الصف رقم {Index}  ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (item[5].ToString().Length > 11)
                {
                    MessageBox.Show("الرقم كبير, الخطأ في الصف رقم ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (item[4].ToString().Trim() == "")
                {
                    MessageBox.Show("الرجاء وضغ مبلغ حد السحب بالاجل, الخطأ في الصف رقم ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }


                if (!clsClientType.ISClientTypeExistsByName(item[2].ToString().Trim()))
                {
                    clsClientType _ClientType = new clsClientType();
                    _ClientType.Name = item[2].ToString().Trim();

                    if (!_ClientType.Save())
                    {
                        MessageBox.Show("Somthing Is wrong!");
                        return false;
                    }
                }



                if (!(item[3].ToString().Trim() == "عادي" || item[3].ToString().Trim() == "ضريبي"))
                {
                    MessageBox.Show("Somthing Is wrong!");
                    return false;
                }
               

                if (!clsPerson.IsPersonExistsByName(item[0].ToString().Trim()) && !clsPerson.IsPhoneNumberExists(item[5].ToString().Trim()))
                    return true;

                if (!_HandleNameAndPhoneIfWasExsistsForAddNew(item[0].ToString().Trim(), item[5].ToString().Trim(), item[6].ToString().Trim()))
                    return false;



                Index++;
            }
            return true;
        }
 
         
        async Task ImportClient(DataTable dt)
        {
            if (!_IsSkipValidationForClient(dt))
                return;

            foreach (DataRow item in dt.Rows)
            {
                _Client = new clsClient();


                _Client.PersonInfo.Name = item[0].ToString();
                _Client.PersonInfo.PhoneNumber = item[5].ToString();
                _Client.ClientClassification = item[3].ToString();
                if (item[6].ToString() == "")
                    _Client.PersonInfo.Address = null;
                else
                    _Client.PersonInfo.Address = item[6].ToString();


                _Client.Limit = clsValidatoin.GetOnlyNumberFromTextDecimal(item[4].ToString());

                if (item[7].ToString() == "")
                    _Client.Note = null;
                else
                    _Client.Note = item[7].ToString();

                _Client.ClientTypeID = clsClientType.GetClientTypeIDByName(item[2].ToString());


                if (string.IsNullOrEmpty(item[1].ToString()))
                {
                    _Client.OutstandingDebtsAddNew = 0;
                }
                else
                {
                    _Client.OutstandingDebtsAddNew = clsValidatoin.GetOnlyNumberFromTextDecimal(item[1].ToString());
                }

                if (!_Client.Save())
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



            }
            MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        async Task ImportExcelData(string filePath)
        {
            DataTable dataTable = new DataTable();

            using (var workbook = new XLWorkbook(filePath))
            {
                // افتراض قراءة الورقة الأولى
                var worksheet = workbook.Worksheets.Worksheet(1);

                // قراءة العناوين (الأعمدة)
                var firstRow = worksheet.Row(1);
                foreach (var cell in firstRow.CellsUsed())
                {
                    dataTable.Columns.Add(cell.Value.ToString());
                }

                // قراءة البيانات (الصفوف) بناءً على عدد الصفوف الموجودة في الورقة
                foreach (var row in worksheet.RowsUsed()) // تجاوز الصف الأول (العناوين)
                {
                    DataRow dataRow = dataTable.NewRow();
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {

                        dataRow[i] = row.Cell(i + 1).Value.ToString();
                    }
                    dataTable.Rows.Add(dataRow);
                }
            }

            if (MessageBox.Show("هل انت متأكد من القائمة ؟ ","",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question) == DialogResult.Yes) 
            {
                  Task task1 = ImportClient(dataTable);
            }


        }
        private void btnImportClientFromExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Excel Files|*.xls;*.xlsx";
                openFileDialog.Title = "Select an Excel File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                   Task task1 = ImportExcelData(filePath);
                }
                else
                {
                    MessageBox.Show("No file selected!");
                }
            }
        }

        private void frmImportFromExcel_Load(object sender, EventArgs e)
        {

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        // End Client
    }
}
