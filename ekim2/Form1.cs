using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ekim2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // girilen sayıyı 10 ile karşılaştırma
            int sayi = Convert.ToInt32(textBox1.Text);
            if (sayi > 10)
            {
                label2.Text = "Girdiğiniz Sayı 10 dan büyüktür";
            }
            if (sayi == 10)
            {
                label2.Text = "Girdiğiniz Sayı 10'a eşittir";
            }
            if (sayi < 10)
            {
                label2.Text = "Girdiğiniz Sayı 10 dan küçüktür";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int s1 = Convert.ToInt32(textBox2.Text);
            int s2 = Convert.ToInt32(textBox3.Text);

            if (s1 < s2)
            {
                label3.Text = "2. sayı 1. sayıdan büyük";
            }
            if (s1 > s2)
            {
                label3.Text = "1. sayı 2. sayıdan büyük";
            }
            if (s1 == s2)
            {
                label3.Text = "Sayılar eşit";
            }



        }

        private void button3_Click(object sender, EventArgs e)
        {
            //yazılı ortalamasıne göre geçti veya kaldı yazan program
            double y1, y2, ortalama;
            y1 = Convert.ToInt32(textBox5.Text);
            y2 = Convert.ToInt32(textBox4.Text);
            ortalama = (y1 + y2) / 2;
            if (ortalama<50)
            {
                label7.Text = "Ortalamanız " + ortalama + " kaldınız";
                label7.ForeColor = Color.Red;
            }
            if (ortalama>=50)
            {
                label7.Text = "Ortalamanız " + ortalama + " Geçtiniz";
                label7.ForeColor = Color.Green;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int sayi;
            sayi = Convert.ToInt32(textBox6.Text);
            if (sayi%10==0)
            {
                label9.Text = "Sayı 10 a tam bölünür";
                label9.ForeColor = Color.Green;
            }
            if (sayi%10!=0)
            {
                label9.Text = "Sayı 10 a tam bölünemez";
                label9.ForeColor = Color.Red;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int dogumYili, yil, yas;
            dogumYili = Convert.ToInt32(textBox7.Text);
            yil = DateTime.Now.Year;
            yas = yil - dogumYili;
            if (yas<18)
            {
                label11.Text = "Çocuksunz";
            }
            if (yas>=18)
            {
                label11.Text = "Artık Çocuk Değilsiniz";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int sayi = Convert.ToInt32(textBox8.Text);
            if (sayi%2==0)
            {
                label13.Text = "Sayı Çifttir";
            }
            if (sayi%2==1)
            {
                label13.Text = "Sayı Tektir";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int sayi = Convert.ToInt32(textBox9.Text);
            if (sayi<0)
            {
                label15.Text = "Sayı NEgatiftir";
            }
            if (sayi>=0)
            {
                label15.Text = "Sayı Pozitiftir";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked)
            {
                label17.Text = "Kadın";
            }
            if (radioButton2.Checked)
            {
                label17.Text = "Erkek";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            double s1, s2, sonuc=0;
            s1 = Convert.ToDouble(textBox11.Text);
            s2 = Convert.ToDouble(textBox10.Text);

            if (radioButton3.Checked)
            {
                sonuc = s1 + s2;
                
            }
            if (radioButton4.Checked)
            {
                sonuc = s1 - s2;
                
            }
            if (radioButton5.Checked)
            {
                sonuc = s1 * s2;
                
            }
            if (radioButton6.Checked)
            {
                sonuc = s1 / s2;
                
            }

            label19.Text = sonuc.ToString();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            if(checkBox1.Checked)
            {
                listBox1.Items.Add("Lamba Açık");
            }
            if (!checkBox1.Checked)
            {
                listBox1.Items.Add("Lamba Kapalı");
            }
            if (checkBox2.Checked)
            {
                listBox1.Items.Add("Kombi Açık");
            }
            if (!checkBox2.Checked)
            {
                listBox1.Items.Add("Kombi Kapalı");
            }
        }
    }
}
