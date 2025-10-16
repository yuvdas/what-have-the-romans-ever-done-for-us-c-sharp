using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WhatHaveTheRomansEverDoneForUs
{
    public partial class Form1 : Form
    {
        double[] numbers = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };//all numbers equivelant to roman numerals
        string[] romanNumerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };//all roman numerals
        double number, division;
        String result = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            number = int.Parse(textBox1.Text);
            for (int index = 0; index < 13; index++)//repeats for all items in numbers
            {
                division = Math.Floor(number / numbers[index]);//calculates amount of times number from list goes into input
                number = number - (division * numbers[index]);//takes decimal equivalent away from input
                for (int counter = 0; counter < division; counter++)//repeats for all 
                {
                    result = result + romanNumerals[index];//adds numeral
                }
            }
            textBox2.Text = result;//outputs result
            result = "";//resets
        }
    }
}
