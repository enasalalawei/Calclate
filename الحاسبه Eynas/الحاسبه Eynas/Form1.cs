using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace الحاسبه_Eynas

{
    public partial class Form1 : Form
    {
        string opertor;
        double result ;
        bool isopertor ;
     

        public Form1()
        {

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
   
        private void butzero_Click(object sender, EventArgs e)
        {
            Button but = (Button) sender;
            if (isopertor==true)
            {
                textinput.Clear();
            }
            if (but.Text==".")
            {
                if (!textinput.Text.Contains("."))
                {
                    textinput.Text+=but.Text;

                }
            }
            else
                textinput.Text+=but.Text;
            isopertor = false;
        }

        private void butsum_Click(object sender, EventArgs e)
        {
            Button but = (Button)sender;
            opertor = but.Text;
            result = double.Parse(textinput.Text);
            isopertor = true;

        }

        private void butequal_Click(object sender, EventArgs e)
        {

            switch (opertor)
            {
                case "+":
                    textinput.Text = (result + double.Parse(textinput.Text)).ToString();
                    break;

                case "-":
                    textinput.Text = (result - double.Parse(textinput.Text)).ToString();
                    break;

                case "*":
                    textinput.Text = (result * double.Parse(textinput.Text)).ToString();
                    break;

                case "/":
                   textinput.Text = (result / double.Parse(textinput.Text)).ToString();
                    break;

                case "%":
                    textinput.Text = (result % double.Parse(textinput.Text)).ToString();
                    break;

            }
             opertor = "";
            result = 0;
             isopertor = false;
     

        }

        private void butCLEAN_Click(object sender, EventArgs e)
        {
            textinput.Clear();
            double result = 0;
             
        }

        private void butexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void butclear_Click(object sender, EventArgs e)
        {
            textinput.Clear();
        }

    }
}
