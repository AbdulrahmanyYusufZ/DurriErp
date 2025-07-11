using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMMSystem.Global_Classes
{
    public class clsUtil
    {
        public static string GenerateGUID()
        {

            // Generate a new GUID
            Guid newGuid = Guid.NewGuid();

            // convert the GUID to a string
            return newGuid.ToString();

        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {

            // Check if the folder exists
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    // If it doesn't exist, create the folder
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;
                }
            }

            return true;
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            // Full file name. Change your file name   
            string fileName = sourceFile;
            FileInfo fi = new FileInfo(fileName);
            string extn = fi.Extension;
            return GenerateGUID() + extn;

        }

        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            // this funciton will copy the image to the
            // project images foldr after renaming it
            // with GUID with the same extention, then it will update the sourceFileName with the new name.

            string DestinationFolder = @"D:\Visual Studio\Completed projects\DVLD Project Final\Project\DVLD\People-Images\";
            //     string DestinationFolder = @"C:\DVLD-People-Images\";
            if (!CreateFolderIfDoesNotExist(DestinationFolder))
            {
                return false;
            }

            string destinationFile = DestinationFolder + ReplaceFileNameWithGUID(sourceFile);
            try
            {
                File.Copy(sourceFile, destinationFile, true);

            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFile;
            return true;
        }


        public static class ReportHelper
        {
            public static void ShowReport(string reportPath, DataTable data, string dataSetName)
            {
                // إنشاء نافذة عرض التقرير
                Form reportForm = new Form
                {
                    Text = "Report Viewer",
                    WindowState = FormWindowState.Maximized
                };

                // إضافة عنصر ReportViewer
                ReportViewer reportViewer = new ReportViewer
                {
                    Dock = DockStyle.Fill
                };
                reportForm.Controls.Add(reportViewer);

                // إعداد التقرير
                reportViewer.LocalReport.ReportPath = reportPath;
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(new ReportDataSource(dataSetName, data));
                reportViewer.RefreshReport();

                // عرض نافذة التقرير
                reportForm.ShowDialog();
            }
        }

        public static void CallCodeReport(ReportDataSource dt)
        {
            string reportPath = @"D:\Visual Studio\Completed projects\BDMM System\BDMM System\Printer\ReportAsLength.rdlc"; // مسار التقرير
            string dataSetName = "DynamicDataSet"; // اسم DataSet مطابق للإعداد في RDLC

            // إنشاء ReportViewer
            ReportViewer reportViewer = new ReportViewer();
            reportViewer.ProcessingMode = ProcessingMode.Local;
            reportViewer.LocalReport.ReportPath = reportPath;

            // إعداد مصدر البيانات
            //ReportDataSource rds = new ReportDataSource(dataSetName, dt);
            //reportViewer.LocalReport.DataSources.Clear(); // إزالة أي مصادر بيانات سابقة
            //reportViewer.LocalReport.DataSources.Add(rds);
        
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(dt);



            // تحديث وإظهار التقرير
            reportViewer.RefreshReport();

            // عرض التقرير في Form
            Form reportForm = new Form();
            reportForm.Controls.Add(reportViewer);
            reportViewer.Dock = DockStyle.Fill;
            reportForm.ShowDialog();
        }




    }
}
