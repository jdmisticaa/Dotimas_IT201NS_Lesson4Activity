using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dotimas_IT201NS_Lesson4Activity
{
    public partial class LessonActivity4 : Form
    {
        public LessonActivity4()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // --- INCOME CALCULATIONS ---
                // Basic Pay
                double ratePerHour = double.Parse(txtRate.Text);
                double hoursWorked = double.Parse(txtNoHours.Text);
                double basicPay = ratePerHour * hoursWorked;
                txtIncome.Text = basicPay.ToString("N2");

                // Honorarium (Sub-total)
                double honRate = string.IsNullOrEmpty(txtHonorRate.Text) ? 0 : double.Parse(txtHonorRate.Text);
                double honHours = string.IsNullOrEmpty(txtHonorHours.Text) ? 0 : double.Parse(txtHonorHours.Text);
                double totalHonorarium = honRate * honHours;
                txtHonorTotal.Text = totalHonorarium.ToString("N2"); // This fixes your missing sub-total

                // Other Income (Sub-total)
                double otherRate = string.IsNullOrEmpty(txtOtherRate.Text) ? 0 : double.Parse(txtOtherRate.Text);
                double otherHours = string.IsNullOrEmpty(txtOtherHours.Text) ? 0 : double.Parse(txtOtherHours.Text);
                double totalOtherIncome = otherRate * otherHours;
                txtOtherTotal.Text = totalOtherIncome.ToString("N2"); // This fixes your missing sub-total

                // Gross Income
                double grossIncome = basicPay + totalHonorarium + totalOtherIncome;
                txtGross.Text = grossIncome.ToString("N2");

                // --- DEDUCTION CALCULATIONS ---
                double sss = double.Parse(txtSSSCont.Text);
                double philHealth = double.Parse(txtPhilHealthCont.Text);
                double pagibig = double.Parse(txtPagibigCont.Text);
                double tax = double.Parse(txtTax.Text);
                double salaryLoan = string.IsNullOrEmpty(txtSalLoan.Text) ? 0 : double.Parse(txtSalLoan.Text);

                double totalDeductions = sss + philHealth + pagibig + tax + salaryLoan;
                txtTotalDeduc.Text = totalDeductions.ToString("N2");

                // --- NET INCOME ---
                double netIncome = grossIncome - totalDeductions;
                txtNetInc.Text = netIncome.ToString("N2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Required numeric fields are empty or contain invalid characters.", "Input Error");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtHonorRate_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // Try to convert the text to a number
                double rate = double.Parse(txtRate.Text);
                // If successful, proceed with your calculation here
            }
            catch (FormatException)
            {
                // This runs ONLY if the user types a letter or invalid character
                MessageBox.Show("Invalid Input! Please enter numbers only.", "Input Error");
                txtRate.Clear();
                txtRate.Focus();
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox) ctrl.Text = string.Empty;
                if (ctrl is GroupBox) // If textboxes are inside GroupBoxes
                {
                    foreach (Control subCtrl in ctrl.Controls)
                    {
                        if (subCtrl is TextBox) subCtrl.Text = string.Empty;
                    }
                }
            }
            txtEmployeeNo.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            var response = MessageBox.Show("Are you sure you want to cancel and clear the form?", "Confirm", MessageBoxButtons.YesNo);
            if (response == DialogResult.Yes)
            {
                btnNew_Click(sender, e); // Reuses the clear logic
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            string summary = $"Employee: {txtSName.Text}\nGross Pay: {txtGross.Text}\nNet Pay: {txtNetInc.Text}";
            MessageBox.Show(summary, "Payroll Summary");
        }

        private void txtOtherRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double rate = double.Parse(txtOtherRate.Text);
            }
            catch (FormatException)
            {              
                MessageBox.Show("Invalid Input! Please enter numbers only!", "Input Error");
                txtOtherRate.Clear();
                txtOtherRate.Focus();
            }
        }
    }
}
