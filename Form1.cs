using System;
using System.Windows.Forms;

namespace scientific_calculator
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        string operation = "";
        bool isNewEntry = true;

        public Form1()
        {
            InitializeComponent();
        }

        // Helper method for number buttons (0-9)
        private void AppendNumber(string num)
        {
            if (txtDisplay.Text == "0" || isNewEntry)
            {
                txtDisplay.Text = num;
                isNewEntry = false;
            }
            else
            {
                txtDisplay.Text += num;
            }
        }

        // Helper method for two-number operators (+, -, *, /, x^y)
        private void SetOperator(string op)
        {
            firstNumber = double.Parse(txtDisplay.Text);
            operation = op;
            isNewEntry = true;
        }

        // --- NUMBER BUTTONS ---
        private void btn0_Click(object sender, EventArgs e) { AppendNumber("0"); }
        private void btn1_Click(object sender, EventArgs e) { AppendNumber("1"); }
        private void btn2_Click(object sender, EventArgs e) { AppendNumber("2"); }
        private void btn3_Click(object sender, EventArgs e) { AppendNumber("3"); }
        private void btn4_Click(object sender, EventArgs e) { AppendNumber("4"); }
        private void btn5_Click(object sender, EventArgs e) { AppendNumber("5"); }
        private void btn6_Click(object sender, EventArgs e) { AppendNumber("6"); }
        private void btn7_Click(object sender, EventArgs e) { AppendNumber("7"); }
        private void btn8_Click(object sender, EventArgs e) { AppendNumber("8"); }
        private void btn9_Click(object sender, EventArgs e) { AppendNumber("9"); }

        // --- DECIMAL POINT ---
        private void btnDot_Click(object sender, EventArgs e)
        {
            if (isNewEntry)
            {
                txtDisplay.Text = "0.";
                isNewEntry = false;
            }
            else if (!txtDisplay.Text.Contains("."))
            {
                txtDisplay.Text += ".";
            }
        }

        // --- BASIC & POWER OPERATORS ---
        private void btnAdd_Click(object sender, EventArgs e) { SetOperator("+"); }
        private void btnSub_Click(object sender, EventArgs e) { SetOperator("-"); }
        private void btnMul_Click(object sender, EventArgs e) { SetOperator("*"); }
        private void btnDiv_Click(object sender, EventArgs e) { SetOperator("/"); }
        private void btnPower_Click(object sender, EventArgs e) { SetOperator("^"); }

        // --- EQUALS BUTTON (=) ---
        private void btnEqual_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(txtDisplay.Text);
            double result = 0;

            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber == 0)
                    {
                        MessageBox.Show("Cannot divide by zero!", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtDisplay.Text = "0";
                        isNewEntry = true;
                        return;
                    }
                    result = firstNumber / secondNumber;
                    break;
                case "^":
                    result = Math.Pow(firstNumber, secondNumber);
                    break;
                default:
                    return;
            }

            txtDisplay.Text = result.ToString();
            operation = "";
            isNewEntry = true;
        }

        // --- CLEAR (C) & BACKSPACE (⌫) ---
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            firstNumber = 0;
            operation = "";
            isNewEntry = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
            else
            {
                txtDisplay.Text = "0";
                isNewEntry = true;
            }
        }

        // --- SCIENTIFIC FUNCTIONS ---
        private void btnSin_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            double radians = val * (Math.PI / 180.0);
            txtDisplay.Text = Math.Round(Math.Sin(radians), 6).ToString();
            isNewEntry = true;
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            double radians = val * (Math.PI / 180.0);
            txtDisplay.Text = Math.Round(Math.Cos(radians), 6).ToString();
            isNewEntry = true;
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            double radians = val * (Math.PI / 180.0);
            txtDisplay.Text = Math.Round(Math.Tan(radians), 6).ToString();
            isNewEntry = true;
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            if (val <= 0)
            {
                MessageBox.Show("Logarithm requires a positive number.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtDisplay.Text = Math.Log10(val).ToString();
            isNewEntry = true;
        }

        private void btnLn_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            if (val <= 0)
            {
                MessageBox.Show("Natural log requires a positive number.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtDisplay.Text = Math.Log(val).ToString();
            isNewEntry = true;
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = Math.PI.ToString();
            isNewEntry = true;
        }

        private void btnFact_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            if (val < 0 || val % 1 != 0 || val > 20)
            {
                MessageBox.Show("Enter a whole number between 0 and 20.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            long fact = 1;
            for (int i = 1; i <= (int)val; i++)
            {
                fact *= i;
            }
            txtDisplay.Text = fact.ToString();
            isNewEntry = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            if (val < 0)
            {
                MessageBox.Show("Cannot calculate square root of a negative number.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            txtDisplay.Text = Math.Sqrt(val).ToString();
            isNewEntry = true;
        }

        private void btnSquare_Click(object sender, EventArgs e)
        {
            double val = double.Parse(txtDisplay.Text);
            txtDisplay.Text = Math.Pow(val, 2).ToString();
            isNewEntry = true;
        }
    }
}