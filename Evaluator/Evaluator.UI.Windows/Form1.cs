using System;
using System.Windows.Forms;
using Evaluator.Core;

namespace Evaluator.UI.Windows
{
    public partial class Form1 : Form
    {
        private string currentExpression = "";
        private string currentResult = "";
        private bool showingResult = false;

        public Form1()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (showingResult)
                {
                    ClearAll();
                    showingResult = false;
                }

                currentExpression += button.Text;
                UpdateDisplay();
            }
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (showingResult && !string.IsNullOrEmpty(currentResult))
                {
                    currentExpression = currentResult;
                    showingResult = false;
                }

                if (!string.IsNullOrEmpty(currentExpression))
                {
                    char lastChar = currentExpression[currentExpression.Length - 1];
                    char newChar = button.Text[0];

                    if (IsArithmeticOperator(lastChar) && IsArithmeticOperator(newChar))
                    {
                        currentExpression = currentExpression.Substring(0, currentExpression.Length - 1);
                    }
                }

                currentExpression += button.Text;
                UpdateDisplay();
            }
        }

        private void BtnDecimal_Click(object sender, EventArgs e)
        {
            if (showingResult)
            {
                ClearAll();
                showingResult = false;
            }

            if (!IsDecimalInCurrentNumber())
            {
                if (string.IsNullOrEmpty(currentExpression) ||
                    IsOperatorChar(currentExpression[currentExpression.Length - 1]))
                {
                    currentExpression += "0.";
                }
                else
                {
                    currentExpression += ".";
                }
                UpdateDisplay();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentExpression))
            {
                currentExpression = currentExpression.Substring(0, currentExpression.Length - 1);
                showingResult = false;
                UpdateDisplay();
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearAll();
            UpdateDisplay();
        }

        private void BtnEquals_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentExpression))
                return;

            try
            {
                double result = ExpressionEvaluator.Evaluate(currentExpression);
                currentResult = result.ToString();
                showingResult = true;
                UpdateDisplay();
            }
            catch (Exception ex)
            {
                currentResult = "Error: " + ex.Message;
                showingResult = true;
                UpdateDisplay();
            }
        }

        private void UpdateDisplay()
        {
            if (showingResult)
            {
                txtDisplay.Text = $"{currentExpression}={currentResult}";
            }
            else
            {
                txtDisplay.Text = currentExpression;
            }

            txtDisplay.SelectionStart = txtDisplay.Text.Length;
            txtDisplay.ScrollToCaret();
        }

        private void ClearAll()
        {
            currentExpression = "";
            currentResult = "";
            showingResult = false;
        }

        private bool IsOperatorChar(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^' || c == '(' || c == ')';
        }

        private bool IsArithmeticOperator(char c)
        {
            return c == '+' || c == '-' || c == '*' || c == '/' || c == '^';
        }

        private bool IsDecimalInCurrentNumber()
        {
            if (string.IsNullOrEmpty(currentExpression))
                return false;

            for (int i = currentExpression.Length - 1; i >= 0; i--)
            {
                char c = currentExpression[i];
                if (IsOperatorChar(c))
                {
                    break;
                }
                if (c == '.')
                {
                    return true;
                }
            }
            return false;
        }
    }
}