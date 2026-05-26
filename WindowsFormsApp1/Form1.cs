using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        ChromeDriver driver;
        public Form1()
        {
            InitializeComponent();

            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.ebay.com/");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string product = textBox1.Text;

            if (textBox1.Text == "")
            {
                MessageBox.Show("Enter search text");
                return;
            }

            driver.FindElement(By.Id("gh-ac")).Clear();
            driver.FindElement(By.Id("gh-ac")).SendKeys(product);

            // old ebay search button id was "gh-btn"
            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            textBox2.Text = driver.Url;
            richTextBox1.Text += driver.Url + "\n";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            driver.Navigate().Back();

            textBox1.Text = "";
            textBox2.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            driver.Quit();
        }
    }
}
