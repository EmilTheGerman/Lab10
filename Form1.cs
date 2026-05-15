using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int buttonCount = 0;
        int textBoxCount = 0;
        public Form1()
        {
            InitializeComponent();
            this.MouseClick += Form1_MouseClick;
            panel1.MouseClick += Panel1_MouseClick;
        }

        private void Panel1_MouseClick(object sender, MouseEventArgs e)
        {
            Button btn = new Button();
            btn.Text = "Button " + (buttonCount + 1);
            btn.Size = new Size(80, 30);

            btn.Location = new Point(e.X, e.Y);
            panel1.Controls.Add(btn);
            buttonCount++;
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (panel1.Bounds.Contains(e.Location))
                return; 
            
            TextBox txt = new TextBox();
            txt.Size = new Size(120, 25);
            txt.Location = new Point(e.X, e.Y);
            this.Controls.Add(txt);
            textBoxCount++;
        }
    }
}
