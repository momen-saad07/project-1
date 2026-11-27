using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsoleApp1
{
    internal class MyForm :Form 
    {

        private TextBox txtDisplay;
        private double y = 0;
        private double x = 0;
        private char op;
        private double rec;
        public MyForm()
        {
            Width = 400;
            Height = 500;
            Text = "Calculatur";
            BackColor = ColorTranslator.FromHtml("#1c1e2e");
            Font = new Font("Cairo", 14);

            this.Icon = new Icon("x.ico");
            
            SetupControls();
        }
        public void SetupControls()
        {

            this.txtDisplay = new TextBox();
            txtDisplay.BackColor = ColorTranslator.FromHtml("#1c1e2e");
            txtDisplay.ForeColor = ColorTranslator.FromHtml("#c3dc6e");
            txtDisplay.Location = new Point(70, 20);
            txtDisplay.Size = new Size(270, 30);
            txtDisplay.Font = new Font("Cairo", 16);
            txtDisplay.ReadOnly = true;
            txtDisplay.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtDisplay);

            Button btn1 = new Button();
            btn1.Text = "1";
            btn1.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn1.Location = new Point(70, 130);
            btn1.Size = new Size(60, 40);
            btn1.Click += (sender, e) => { txtDisplay.Text += "1"; }; 
            this.Controls.Add(btn1);

            Button btn2 = new Button();
            btn2.Text = "2";
            btn2.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn2.Location = new Point(140, 130);
            btn2.Size = new Size(60, 40);
            btn2.Click += (sender, e) => { txtDisplay.Text += "2"; };  
            this.Controls.Add(btn2);

            Button btn3 = new Button();
            btn3.Text = "3";
            btn3.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn3.Location = new Point(210, 130);
            btn3.Size = new Size(60, 40);
            btn3.Click += (sender, e) => { txtDisplay.Text += "3"; };  
            this.Controls.Add(btn3);

            Button btn4 = new Button();
            btn4.Text = "4";
            btn4.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn4.Location = new Point(70, 200);
            btn4.Size = new Size(60, 40);
            btn4.Click += (sender, e) => { txtDisplay.Text += "4"; };  
            this.Controls.Add(btn4);

            Button btn5 = new Button();
            btn5.Text = "5";
            btn5.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn5.Location = new Point(140, 200);
            btn5.Size = new Size(60, 40);
            btn5.Click += (sender, e) => { txtDisplay.Text += "5"; };  
            this.Controls.Add(btn5);

            Button btn6 = new Button();
            btn6.Text = "6";
            btn6.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn6.Location = new Point(210, 200);
            btn6.Size = new Size(60, 40);
            btn6.Click += (sender, e) => { txtDisplay.Text += "6"; };  
            this.Controls.Add(btn6);

            Button btn7 = new Button();
            btn7.Text = "7";
            btn7.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn7.Location = new Point(70, 270);
            btn7.Size = new Size(60, 40);
            btn7.Click += (sender, e) => { txtDisplay.Text += "7"; };  
            this.Controls.Add(btn7);

            Button btn8 = new Button();
            btn8.Text = "8";
            btn8.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn8.Location = new Point(140, 270);
            btn8.Size = new Size(60, 40);
            btn8.Click += (sender, e) => { txtDisplay.Text += "8"; };  
            this.Controls.Add(btn8);

            Button btn9 = new Button();
            btn9.Text = "9";
            btn9.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn9.Location = new Point(210, 270);
            btn9.Size = new Size(60, 40);
            btn9.Click += (sender, e) => { txtDisplay.Text += "9"; }; 
            this.Controls.Add(btn9);

            Button btn0 = new Button();
            btn0.Text = "0";
            btn0.ForeColor = ColorTranslator.FromHtml("#ffc777");
            btn0.Location = new Point(70, 340);
            btn0.Size = new Size(200, 40);
            btn0.Click += (sender, e) => { txtDisplay.Text += "0"; }; 
            this.Controls.Add(btn0);
            //**********************operation buttons**********************
            Button btnPlus = new Button();
            btnPlus.Text = "+";
            btnPlus.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnPlus.Location = new Point(280, 70);
            btnPlus.Size = new Size(60, 40);
            btnPlus.Click += (sender, e) =>
            {
                //txtDisplay.Text += "+";
                x = double.Parse(txtDisplay.Text);
                op = '+';
                txtDisplay.Clear();
            };
            this.Controls.Add(btnPlus);

            Button btnclear = new Button();
            btnclear.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnclear.BackColor = ColorTranslator.FromHtml("#1c1e2e");
            btnclear.Text = "C";
            btnclear.Location = new Point(70, 70);
            btnclear.Size = new Size(200, 40);
            btnclear.Click += (sender, e) =>
            { 
                txtDisplay.Clear();
            };
            this.Controls.Add(btnclear);

            Button btnDiv = new Button();
            btnDiv.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnDiv.Text = "/";
            btnDiv.Location = new Point(280, 270);
            btnDiv.Size = new Size(60, 40);
            btnDiv.Click += (sender, e) => 
            { 
                //txtDisplay.Text += "+";
                x = double.Parse(txtDisplay.Text);
                op = '/';
                txtDisplay.Clear();
            };
            this.Controls.Add(btnDiv);

            Button btnmul = new Button();
            btnmul.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnmul.Text = "*";
            btnmul.Location = new Point(280, 200);
            btnmul.Size = new Size(60, 40);
            btnmul.Click += (sender, e) => 
            { 
                //txtDisplay.Text += "+";
                x = double.Parse(txtDisplay.Text);
                op = '*';
                txtDisplay.Clear();
            };
            this.Controls.Add(btnmul);

            Button btnsu = new Button();
            btnsu.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnsu.Text = "-";
            btnsu.Location = new Point(280, 130);
            btnsu.Size = new Size(60, 40);
            btnsu.Click += (sender, e) => 
            { 
                //txtDisplay.Text += "+";
                x = double.Parse(txtDisplay.Text);
                op = '-';
                txtDisplay.Clear();
            };
            this.Controls.Add(btnsu);

            Button btnEqual = new Button();
            btnEqual.ForeColor = ColorTranslator.FromHtml("#a999ff");
            btnEqual.Text = "=";
            btnEqual.Location = new Point(280, 340);
            btnEqual.Size = new Size(70, 40);
            btnEqual.Click += BtnEqual_Click;
            this.Controls.Add(btnEqual);
            //**********************operation buttons**********************
        }
        public void BtnEqual_Click(object sender, EventArgs e)
        {
            y = double.Parse(txtDisplay.Text);
            Calculator calc= new Calculator();
            calc.x = x;
            calc.y = y;
            calc.rec = calc.operation(op);
            txtDisplay.Text = calc.rec.ToString();
            
        }

    }
}
