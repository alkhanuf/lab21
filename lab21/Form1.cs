using System;
using System.Windows.Forms;

namespace lab21
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtGrades.Text = Properties.Settings.Default.input;
            lblFive.Text = Properties.Settings.Default.fiveResult;
            lblFour.Text = Properties.Settings.Default.fourResult;
            lblThree.Text = Properties.Settings.Default.threeResult;
            lblTwo.Text = Properties.Settings.Default.twoResult;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string input = txtGrades.Text.Trim();

            string[] gradesArr = input.Split(' ');



            Grades result = Utils.CountGrades(gradesArr);

            lblFive.Text = "пятерок: " + result.countFive;
            lblFour.Text = "четверок: " + result.countFour;
            lblThree.Text = "троек: " + result.countThree;
            lblTwo.Text = "двоек: " + result.countTwo;



            Properties.Settings.Default.input = input;

            Properties.Settings.Default.fiveResult = lblFive.Text;
            Properties.Settings.Default.fourResult = lblFour.Text;
            Properties.Settings.Default.threeResult = lblThree.Text;
            Properties.Settings.Default.twoResult = lblTwo.Text;

            Properties.Settings.Default.Save();
        }


    }
}