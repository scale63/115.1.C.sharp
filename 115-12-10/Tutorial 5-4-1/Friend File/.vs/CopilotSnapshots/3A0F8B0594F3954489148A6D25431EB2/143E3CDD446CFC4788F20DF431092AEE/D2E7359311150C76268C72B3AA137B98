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
using System.Linq.Expressions;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
         try



            {
                StreamWriter outputFile;
                outputFile =File.AppendText (@"C:\Users\m303\Desktop\Friend.txt");

                if (saveFile.ShowDialog() == DialogResult.OK) 
                { outputFile = File.AppendText(saveFile.FileName);

               

                 outputFile.WriteLine(nameTextBox.Text); 
                 outputFile.Close();

                }
                else
                {
                    MessageBox.Show("檔案未儲存");
                }   
             }   
                catch (Exception ex)
                    {
                        MessageBox.Show("發生錯誤" + ex.Message);
                    }
                
            
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void saveFileDialog2_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
