using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using _03_Laboratory_Exercise_1.Delegates;

namespace _03_Laboratory_Exercise_1
{
    public partial class frmConfirmation : Form
    {
        frmConfirmation frmConfirm;
        public frmConfirmation()
        {
            InitializeComponent();
            frmConfirm = new frmConfirmation();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmConfirm.Close();
        }

        private void frmConfirmation_Load(object sender, EventArgs e)
        {
            lblStudentNo.Text = StudentInformationClass.SetStudentNo.ToString();
            lblName.Text = StudentInformationClass.SetFullName;
            lblProgram.Text = StudentInformationClass.SetProgram;
            lblAge.Text = StudentInformationClass.SetBirthday;
            lblBirthday.Text = StudentInformationClass.SetGender;
            lblGender.Text = StudentInformationClass.SetContactNo.ToString();
            lblProgram.Text = StudentInformationClass.SetAge.ToString();
        }
    }
}
