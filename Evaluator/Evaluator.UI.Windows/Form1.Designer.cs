namespace Evaluator.UI.Windows
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtDisplay = new System.Windows.Forms.TextBox();
            btn7 = new System.Windows.Forms.Button();
            btn8 = new System.Windows.Forms.Button();
            btn9 = new System.Windows.Forms.Button();
            btnOpenParen = new System.Windows.Forms.Button();
            btnCloseParen = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btn4 = new System.Windows.Forms.Button();
            btn5 = new System.Windows.Forms.Button();
            btn6 = new System.Windows.Forms.Button();
            btnMultiply = new System.Windows.Forms.Button();
            btnDivide = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();
            btn1 = new System.Windows.Forms.Button();
            btn2 = new System.Windows.Forms.Button();
            btn3 = new System.Windows.Forms.Button();
            btnAdd = new System.Windows.Forms.Button();
            btnSubtract = new System.Windows.Forms.Button();
            btnPower = new System.Windows.Forms.Button();
            btn0 = new System.Windows.Forms.Button();
            btnDecimal = new System.Windows.Forms.Button();
            btnEquals = new System.Windows.Forms.Button();

            SuspendLayout();


            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 400);
            Text = "Functions Evaluator";
            BackColor = System.Drawing.Color.Black;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;


            txtDisplay.Location = new System.Drawing.Point(20, 20);
            txtDisplay.Size = new System.Drawing.Size(360, 60);
            txtDisplay.Font = new System.Drawing.Font("Consolas", 14F, System.Drawing.FontStyle.Bold);
            txtDisplay.BackColor = System.Drawing.Color.Green;
            txtDisplay.ForeColor = System.Drawing.Color.White;
            txtDisplay.ReadOnly = true;
            txtDisplay.Multiline = true;
            txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            SetupButton(btn7, 20, 100, "7", NumberButton_Click);
            SetupButton(btn8, 80, 100, "8", NumberButton_Click);
            SetupButton(btn9, 140, 100, "9", NumberButton_Click);
            SetupButton(btnOpenParen, 200, 100, "(", OperatorButton_Click);
            SetupButton(btnCloseParen, 260, 100, ")", OperatorButton_Click);
            SetupButton(btnDelete, 320, 100, "Del", BtnDelete_Click, 60);


            SetupButton(btn4, 20, 160, "4", NumberButton_Click);
            SetupButton(btn5, 80, 160, "5", NumberButton_Click);
            SetupButton(btn6, 140, 160, "6", NumberButton_Click);
            SetupButton(btnMultiply, 200, 160, "*", OperatorButton_Click);
            SetupButton(btnDivide, 260, 160, "/", OperatorButton_Click);
            SetupButton(btnClear, 320, 160, "Clear", BtnClear_Click, 60);


            SetupButton(btn1, 20, 220, "1", NumberButton_Click);
            SetupButton(btn2, 80, 220, "2", NumberButton_Click);
            SetupButton(btn3, 140, 220, "3", NumberButton_Click);
            SetupButton(btnAdd, 200, 220, "+", OperatorButton_Click);
            SetupButton(btnSubtract, 260, 220, "-", OperatorButton_Click);
            SetupButton(btnPower, 320, 220, "^", OperatorButton_Click, 60);


            SetupButton(btn0, 20, 280, "0", NumberButton_Click, 110);
            SetupButton(btnDecimal, 140, 280, ".", BtnDecimal_Click);
            SetupButton(btnEquals, 200, 280, "=", BtnEquals_Click, 180);


            ApplyStyles();

            Controls.Add(txtDisplay);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnOpenParen);
            Controls.Add(btnCloseParen);
            Controls.Add(btnDelete);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btnMultiply);
            Controls.Add(btnDivide);
            Controls.Add(btnClear);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btnAdd);
            Controls.Add(btnSubtract);
            Controls.Add(btnPower);
            Controls.Add(btn0);
            Controls.Add(btnDecimal);
            Controls.Add(btnEquals);

            ResumeLayout(false);
        }

        private void SetupButton(System.Windows.Forms.Button button, int x, int y, string text, System.EventHandler clickHandler, int width = 50)
        {
            button.Location = new System.Drawing.Point(x, y);
            button.Size = new System.Drawing.Size(width, 50);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            button.Click += clickHandler;
        }

        private void ApplyStyles()
        {
            var numberButtons = new[] { btn0, btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
            foreach (var btn in numberButtons)
            {
                btn.BackColor = System.Drawing.Color.White;
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            }

            var operatorButtons = new[] { btnAdd, btnSubtract, btnMultiply, btnDivide, btnPower, btnOpenParen, btnCloseParen };
            foreach (var btn in operatorButtons)
            {
                btn.BackColor = System.Drawing.Color.Orange;
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            }

            var controlButtons = new[] { btnEquals, btnClear, btnDelete, btnDecimal };
            foreach (var btn in controlButtons)
            {
                btn.BackColor = System.Drawing.Color.Orange;
                btn.ForeColor = System.Drawing.Color.Black;
                btn.Font = new System.Drawing.Font("Arial", btn == btnEquals ? 16F : 10F, System.Drawing.FontStyle.Bold);
            }
        }

        private System.Windows.Forms.TextBox txtDisplay;
        private System.Windows.Forms.Button btn7, btn8, btn9, btnOpenParen, btnCloseParen, btnDelete;
        private System.Windows.Forms.Button btn4, btn5, btn6, btnMultiply, btnDivide, btnClear;
        private System.Windows.Forms.Button btn1, btn2, btn3, btnAdd, btnSubtract, btnPower;
        private System.Windows.Forms.Button btn0, btnDecimal, btnEquals;
    }
}