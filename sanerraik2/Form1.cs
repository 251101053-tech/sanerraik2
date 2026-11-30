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
using System.Globalization;
namespace sanerraik2
{
    public partial class Form1: Form
    {
        public Form1()
        {
            //   Thread.CurrentThread.CurrentUICulture = new CultureInfo(tr-TR);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Properties.Settings.Default.Dil);
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            DilDegis("tr-TR");
        }

        private void button2_Click(object sender, EventArgs e)
        {

            DilDegis("en-US");
            
        }
        public void DilDegis(string secilen)
        {
            Properties.Settings.Default.Dil=secilen;
            Properties.Settings.Default.Save();

            Thread.CurrentThread.CurrentUICulture = new CultureInfo(Properties.Settings.Default.Dil);
            this.Controls.Clear();
            this.InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DilDegis("de-DE");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DilDegis("ar-SA");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DilDegis("zh-CN");
        }
    }
}
