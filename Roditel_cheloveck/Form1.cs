using roditel_rabochie;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Roditel_cheloveck
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            panel1.Enabled = !radioButton_Manager.Checked;
            label_Salary_manager.Enabled = (radioButton_Manager.Checked);
            textBox_Salary_manager.Enabled = (radioButton_Manager.Checked);
        }

        private void button_add_Click(object sender, EventArgs e)
        {
            Cheloveck person;
            if (radioButton_Employee.Checked)
            {
                person = new Employee(
                    textBox_fio.Text,
                    dateTimePicker_data_rozhd.Value,
                    Convert.ToDouble(textBox_Salary.Text),
                    dateTimePicker_nanimanie.Value);
                listBox1.Items.Add(person);

            }
            if (radioButton_Manager.Checked)
            {
               /*
                    person = new Manager(
                    textBox_fio.Text,
                    dateTimePicker_data_rozhd.Value,
                    Convert.ToDouble(textBox_Salary.Text),
                    dateTimePicker_nanimanie.Value);
                listBox1.Items.Add(person);
                */
            }
        }
    }
}
