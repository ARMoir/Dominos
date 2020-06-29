using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dominos
{
    public partial class Form1 : Form
    {
        public static List<string> Used = new List<string>();
        public static List<string> MyHand = new List<string>();
        public static List<string> ComputerHand = new List<string>();
        public static Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            Used.Clear();
            MyHand.Clear();
            ComputerHand.Clear();

            bool Hand = true;
            //MyHand.Add("6|6");
            //Used.Add("6|6");
            for (int i = 0; Used.Count < 13; i++)
            {

                string RndDomino = Convert.ToString(rnd.Next(27));
                string Domino = GetDominos(RndDomino);
                bool Check = UsedDomino(Domino);

                if (Check == false)
                {

                    if (Hand == true)
                    {
                        MyHand.Add(Domino);
                        Hand = false;
                    }
                    else
                    {
                        ComputerHand.Add(Domino);
                        Hand = true;
                    }
                }
            }

            int x = 0;
            foreach (var RichTextBox in Controls.OfType<RichTextBox>())
            {
                if (RichTextBox.Name.StartsWith("D"))
                {
                    if (MyHand.Count > x)
                    {
                        RichTextBox.Text = MyHand[x];
                    }
                    else
                    {
                        RichTextBox.Text = "";
                    }
                    x++;
                }
            }
            //D1.AppendText(MyHand[0]);
            //D2.AppendText(MyHand[1]);
            //D3.AppendText(MyHand[2]);
            //D4.AppendText(MyHand[3]);
            //D5.AppendText(MyHand[4]);
            //D6.AppendText(MyHand[5]);
            //D7.AppendText(MyHand[6]);


           

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            

            if (MyHand.Contains("6|6"))
            {
                Middle.Text = "6|6";
                MyHand.Remove("6|6");
            }
            else if (ComputerHand.Contains("6|6"))
            {
                Middle.Text = "6|6";
                ComputerHand.Remove("6|6");
            }
            else if (MyHand.Contains("5|5"))
            {
                Middle.Text = "5|5";
                MyHand.Remove("5|5");
            }
            else if (ComputerHand.Contains("5|5"))
            {
                Middle.Text = "5|5";
                ComputerHand.Remove("5|5");
            }
            else if (MyHand.Contains("4|4"))
            {
                Middle.Text = "4|4";
                MyHand.Remove("4|4");
            }
            else if (ComputerHand.Contains("4|4"))
            {
                Middle.Text = "4|4";
                ComputerHand.Remove("4|4");
            }
            else if (MyHand.Contains("3|3"))
            {
                Middle.Text = "3|3";
                MyHand.Remove("3|3");
            }
            else if (ComputerHand.Contains("3|3"))
            {
                Middle.Text = "3|3";
                ComputerHand.Remove("3|3");
            }
            else if (MyHand.Contains("2|2"))
            {
                Middle.Text = "2|2";
                MyHand.Remove("2|2");
            }
            else if (ComputerHand.Contains("2|2"))
            {
                Middle.Text = "2|2";
                ComputerHand.Remove("2|2");
            }
            else if (MyHand.Contains("1|1"))
            {
                Middle.Text = "1|1";
                MyHand.Remove("1|1");
            }
            else if (ComputerHand.Contains("1|1"))
            {
                Middle.Text = "1|1";
                ComputerHand.Remove("1|1");
            }
            else if (MyHand.Contains("0|0"))
            {
                Middle.Text = "0|0";
                MyHand.Remove("0|0");
            }
            else if (ComputerHand.Contains("0|0"))
            {
                Middle.Text = "0|0";
                ComputerHand.Remove("0|0");
            }

            int x = 0;
            foreach (var RichTextBox in Controls.OfType<RichTextBox>())
            {
                if (RichTextBox.Name.StartsWith("D"))
                {
                    if (MyHand.Count > x)
                    {
                        RichTextBox.Text = MyHand[x];
                    }
                    else
                    {
                        RichTextBox.Text = "";
                    }
                    x++;
                }
            }
        }

        public static string GetDominos(string dominosvalue)
        {
            //Create Card Names
            NameValueCollection Dominos = new NameValueCollection()
            {
             { "0", "0|0" },{ "1", "1|1" },{ "2", "1|0" },{ "3", "2|2" },{ "4", "2|1" },{ "5", "2|0" },
             { "6", "3|3" },{ "7", "3|2" },{ "8", "3|1" },{ "9", "3|0" },{ "10", "4|4" },{ "11", "4|3" },
             { "12", "4|2" },{ "13", "4|1" },{ "14", "4|0" },{ "15", "5|5" },{ "16", "5|4" },{ "17", "5|3" },
             { "18", "5|2" },{ "19", "5|1" },{ "20", "5|0" },{ "21", "6|6" },{ "22", "6|5" },{ "23", "6|4" },
             { "24", "6|3" },{ "25", "6|2" },{ "26", "6|1" },{ "27", "6|0" }
           
            };
            return Dominos[dominosvalue];
        }

        public static bool UsedDomino(string Domino)
        {
            //Check if card is in use
            bool Check = true;
            if (Used.Contains(Domino))
            {
                Check = true;
            }
            else
            {
                Used.Add(Domino);
                Check = false;
            }
            return Check;
        }
    }
}
