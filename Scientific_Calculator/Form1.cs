using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scientific_Calculator
{
    public partial class Form1 : Form
    {
        double EnterFirstValue, EnterSecondValue;
        string Op;

        private void EnterNumbers(object sender, EventArgs e)
        {
            Button num = (Button)sender;
            if (Result.Text=="0")
                Result.Text = "";
            {
                if (num.Text == ".")
                {
                    if (!Result.Text.Contains("."))
                        Result.Text = Result.Text + num.Text;
                }
                else
                {
                    Result.Text = Result.Text + num.Text;
                }
            }
        }

        private void Operators(object sender, EventArgs e)
        {
            Button num = (Button)sender;
            EnterFirstValue = Convert.ToDouble(Result.Text);
            Op = num.Text;
            Result.Text = "";
        }



        private void btnEqual_Click(object sender, EventArgs e)
        {
            EnterSecondValue = Convert.ToDouble(Result.Text);
            switch (Op)
            {
                case "+":
                    Result.Text = (EnterFirstValue + EnterSecondValue).ToString();
                    break;

                case "-":
                    Result.Text = (EnterFirstValue - EnterSecondValue).ToString();
                    break;

                case "*":
                    Result.Text = (EnterFirstValue * EnterSecondValue).ToString();
                    break;

                case "/":
                    Result.Text = (EnterFirstValue / EnterSecondValue).ToString();
                    break;

                case "Exp":
                    double x=Convert.ToDouble(Result.Text);
                    double y;
                    y = EnterSecondValue;
                    Result.Text = Math.Exp(x * Math.Log(y * 4)).ToString();
                    break;

                case "Mod":
                    Result.Text = (EnterFirstValue % EnterSecondValue).ToString();
                    break;
                default:
                    break;
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            Result.Text = "0";
        }

        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            Result.Text = "0";
            string first, second;

            first = Convert.ToString(EnterFirstValue);
            second = Convert.ToString(EnterSecondValue);

            first = "";
            second = "";
        }

        private void btnPN_Click(object sender, EventArgs e)
        {
            double r = Convert.ToDouble(Result.Text);
            Result.Text = Convert.ToString(-1 * r); 
        }

        private void btnBS_Click(object sender, EventArgs e)
        {
            if (Result.Text.Length > 0)
            {
                Result.Text = Result.Text.Remove(Result.Text.Length - 1, 1);
            }

            if (Result.Text=="") 
            {
                Result.Text = "0";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 315;
            this.Height = 484;
            Result.Width = 273;
        }

        private void standardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 315;
            this.Height = 484;
            Result.Width = 273;
        }

        private void scienticToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Width = 605;
            this.Height = 484;
            Result.Width = 563;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult ExitCalculator;
            ExitCalculator=MessageBox.Show("Confirm that you want to exit","Scientific Calculator",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ExitCalculator == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void Result_TextChanged(object sender, EventArgs e)
        {
            TextBox resultBox = sender as TextBox;

            if (resultBox == null) return;
            string allowedChars = "0123456789+-*/().^";

            string filteredText = new string(resultBox.Text.Where(c => allowedChars.Contains(c)).ToArray());

            if (resultBox.Text != filteredText)
            {
                int cursorPosition = resultBox.SelectionStart;
                resultBox.Text = filteredText;
                resultBox.SelectionStart = Math.Min(cursorPosition, filteredText.Length);
            }
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            Result.Text = "3.141592653589793238462643383279502884197";
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            double log = Convert.ToDouble(Result.Text);
            log = Math.Log10(log);
            Result.Text = Convert.ToString(log);
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double sqrt = Convert.ToDouble(Result.Text);
            sqrt = Math.Sqrt(sqrt);
            Result.Text = Convert.ToString(sqrt);
        }

        private void btnPower2_Click(object sender, EventArgs e)
        {
            double a;
            a = Convert.ToDouble(Result.Text) * Convert.ToDouble(Result.Text);
            Result.Text = Convert.ToString(a);
        }

        private void btnPower3_Click(object sender, EventArgs e)
        {
            double a, b, c, d;
            b = Convert.ToDouble(Result.Text);
            c = Convert.ToDouble(Result.Text);
            d = Convert.ToDouble(Result.Text);
            a = (b * c * d);
            Result.Text = Convert.ToString(a);
        }

        private void btnSin_Click(object sender, EventArgs e)
        {
            double sin = Convert.ToDouble(Result.Text);
            sin = Math.Sin(sin);
            Result.Text = Convert.ToString(sin);
        }

        private void btnSinh_Click(object sender, EventArgs e)
        {
            double sinh = Convert.ToDouble(Result.Text);
            sinh = Math.Sinh(sinh);
            Result.Text = Convert.ToString(sinh);
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            double cos = Convert.ToDouble(Result.Text);
            cos = Math.Cos(cos);
            Result.Text = Convert.ToString(cos);
        }

        private void btnCosh_Click(object sender, EventArgs e)
        {
            double cosh = Convert.ToDouble(Result.Text);
            cosh = Math.Cosh(cosh);
            Result.Text = Convert.ToString(cosh);
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            double tan = Convert.ToDouble(Result.Text);
            tan = Math.Tan(tan);
            Result.Text = Convert.ToString(tan);
        }

        private void btnTanh_Click(object sender, EventArgs e)
        {
            double tanh = Convert.ToDouble(Result.Text);
            tanh = Math.Tanh(tanh);
            Result.Text = Convert.ToString(tanh);
        }

        private void btnLn_Click(object sender, EventArgs e)
        {
            double lnx = Convert.ToDouble(Result.Text);
            lnx = Math.Tanh(lnx);
            Result.Text = Convert.ToString(lnx);
        }

        private void btnDivx_Click(object sender, EventArgs e)
        {
            double s;
            s = Convert.ToDouble(1.0 / Convert.ToDouble(Result.Text));
            Result.Text = Convert.ToString(s);
        }

        private void btnPercent_Click(object sender, EventArgs e)
        {
            double h;
            h = Convert.ToDouble(Result.Text)/Convert.ToDouble(100);
            Result.Text = Convert.ToString(h);
        }

        private void btnDec_Click(object sender, EventArgs e)
        {
            double dec = Convert.ToDouble(Result.Text);
            int i1 = Convert.ToInt32(dec);
            int i2 = (int)dec;
            Result.Text = Convert.ToString(i2);
        }

        private void btnBin_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Result.Text);
            Result.Text = Convert.ToString(a, 2);
        }

        private void btnOct_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Result.Text);
            Result.Text = Convert.ToString(a, 8);
        }

        private void btnHex_Click(object sender, EventArgs e)
        {
            int a = int.Parse(Result.Text);
            Result.Text = Convert.ToString(a, 16);
        }

        public Form1()
        {
            InitializeComponent();
        }
    }
}
