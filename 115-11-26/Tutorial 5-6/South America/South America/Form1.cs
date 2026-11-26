using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace South_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            
            // 這裡是取得國家按鈕的點擊事件處理程式。
            try
            {
                StreamReader inputFile;
                inputFile = File.OpenText("Countries.text");
                while (!inputFile.EndOfStream)
                {
                    string country = inputFile.ReadLine();
                    countriesListBox.Items.Add(country);
                }
                inputFile.Close();

            }
            catch 
            {
                MessageBox.Show("發生錯誤:");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
