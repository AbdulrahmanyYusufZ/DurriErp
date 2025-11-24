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
using System.Drawing;
using System.Drawing.Imaging;
namespace BDMM_System
{
    public partial class Test : BaseForm
    {
        public Test()
        {
            InitializeComponent();
        }
        private void _SubscribeToEvent()
        {
            ctrlGetBetweenDate1.DataBack += MyUserControl_OnButtonClicked; // الاشتراك في الحدث
 
        }
        private void MyUserControl_OnButtonClicked(object sender, DateTime StartDate, DateTime EndDate)
        {
            // الكود الذي تريد تنفيذه عند الضغط على الزر داخل UserControl
            MessageBox.Show(StartDate.ToString(), EndDate.ToString());
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            _SubscribeToEvent();
        }
        int Counter = 0;
        private void _FillData()
        {


            for (int i = 1; i < 100; i++)
            {
                Counter += i;
            }
        }

        private async void MainPro()
        {
            int Counter2 = 0;

            Thread t1 = new Thread(_FillData);
            t1.Start();
 
 
            for (int i = 200; i < 400; i++)
            {
                Counter2 += i;
            }

         //   await t1; 

            int Calculate = Counter + Counter2;
            MessageBox.Show($"Result =  {Counter}");

        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

  
    }
 
}
