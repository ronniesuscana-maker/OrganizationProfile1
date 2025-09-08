using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OrganizationProfile1
{


    public partial class frmRegistration : Form
    {

        private frmConfirmation1 frmConfirm = new frmConfirmation1();

        public long StudentNumber(string studNum)
        {
            try
            {
                _StudentNo = long.Parse(studNum);
                return _StudentNo;
            }
            catch (FormatException)
            {
                throw new FormatException("Invalid format for Student Number.");
            }
            catch (OverflowException)
            {
                throw new OverflowException("Student Number is too large.");
            }
            catch (ArgumentNullException)
            {
                throw new ArgumentNullException("Student Number cannot be empty.");
            }
        }

        public long ContactNo(string Contact)
        {
            if (Regex.IsMatch(Contact, @"^[0-9]{10,11}$"))
            {
                _ContactNo = long.Parse(Contact);
            }
            else
            {
                if (string.IsNullOrEmpty(Contact)) throw new ArgumentNullException("Contact No cannot be empty.");
                if (!Regex.IsMatch(Contact, @"^[0-9]+$")) throw new FormatException("Invalid format for Contact No.");
                throw new OverflowException("Contact No length invalid.");
            }
            return _ContactNo;
        }

        public string FullName(string LastName, string FirstName, string MiddleInitial)
        {
            // OK NA LAGYAN MO TRY CATCH DITO


            if (Regex.IsMatch(LastName, @"^[a-zA-Z]+$") && Regex.IsMatch(FirstName, @"^[a-zA-Z]+$") && Regex.IsMatch(MiddleInitial, @"^[a-zA-Z]+$"))
            {
                _FullName = LastName + ", " + FirstName + ", " + MiddleInitial;
            }
            else
            {
                if (string.IsNullOrEmpty(LastName) || string.IsNullOrEmpty(FirstName)) throw new ArgumentNullException("Name fields cannot be empty.");
                throw new FormatException("Invalid characters in name.");
            }
            return _FullName;
        }

        public int Age(string age)
        {
            if (Regex.IsMatch(age, @"^[0-9]{1,3}$"))
            {
                _Age = Int32.Parse(age);
            }
            else
            {
                if (string.IsNullOrEmpty(age)) throw new ArgumentNullException("Age cannot be empty.");
                if (!Regex.IsMatch(age, @"^[0-9]+$")) throw new FormatException("Invalid format for Age.");
                throw new OverflowException("Age is out of range.");
            }
            return _Age;
        }


        
        public void ValidateStudentNo(string studentNo)
        {
            try
            {
                if (Regex.IsMatch(studentNo, @"^\d{8}$"))
                {
                    // Valid
                }
                else
                {
                    throw new Exception("Invalid Student Number format.");
                }
            }
            catch
            {
                throw;
            }
        }

        



        public frmRegistration()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox5_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void maskedTextBox4_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }


        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {

            string[] ListOfProgram = new string[] { "BS Information Technology", "BS Computer Science", "BS Information Systems", "BS in Accountancy", "BS in Hospitality Management", "BS in Tourism Management" };
                for (int i = 0; i < ListOfProgram.Length; i++)
                {
                    cbPrograms.Items.Add(ListOfProgram[i].ToString());
                }

            string[] Genders = new string[] { "Male", "Female" };

            for (int i = 0; i < Genders.Length; i++) {
                cbGender.Items.Add(Genders[i].ToString());
            }

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                StudentInformationClass.SetFullName = FullName(txtLastName.Text, txtFirstName.Text, txtMiddleInitial.Text);
                StudentInformationClass.SetStudentNo = (int)StudentNumber(txtStudentNo.Text);
                StudentInformationClass.SetProgram = cbPrograms.Text;
                StudentInformationClass.SetGender = cbGender.Text;
                StudentInformationClass.SetContactNo = (int)ContactNo(txtContactNo.Text);
                StudentInformationClass.SetAge = Age(txtAge.Text);
                StudentInformationClass.SetBirthday = datePickerBirthday.Value.ToString("yyyyMM-dd");

                frmConfirm.ShowDialog();
            }
            catch(ArgumentException ae)
            {
                MessageBox.Show(ae.Message);
            }
            catch(IndexOutOfRangeException iore)
            {
                MessageBox.Show(iore.Message);
            }
            catch (FormatException fe)
            {
                MessageBox.Show(fe.Message);
            }
            catch(OverflowException ofe)
            {
                MessageBox.Show(ofe.Message);
            }
            
        }
    }
}
