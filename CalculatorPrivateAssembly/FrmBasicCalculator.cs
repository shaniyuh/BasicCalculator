using System;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class FrmBasicCalculator : Form
    {
        public FrmBasicCalculator()
        {
            InitializeComponent();
        }

        private void FrmBasicCalculator_Load(object sender, EventArgs e)
        {
            cboOperator.SelectedIndex = 0;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            float num1, num2, result = 0;

            if (!float.TryParse(txtNumber1.Text, out num1) ||
                !float.TryParse(txtNumber2.Text, out num2))
            {
                MessageBox.Show("Please enter valid numbers.");
                return;
            }

            switch (cboOperator.Text)
            {
                case "+":
                    result = BasicComputation.Addition(num1, num2);
                    break;
                case "-":
                    result = BasicComputation.Subtraction(num1, num2);
                    break;
                case "*":
                    result = BasicComputation.Multiplication(num1, num2);
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        return;
                    }
                    result = BasicComputation.Division(num1, num2);
                    break;
            }

            lblResult.Text = result.ToString();
        }
    }
}