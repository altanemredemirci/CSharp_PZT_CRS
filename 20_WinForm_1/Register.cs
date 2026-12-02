using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace _20_WinForm_1
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txt_name.Text) || string.IsNullOrEmpty(txt_surname.Text) || string.IsNullOrEmpty(txt_username.Text) || string.IsNullOrEmpty(txt_password.Text))
            {
                MessageBox.Show("Lütfen Alanları Doldurunuz!!","HATA",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            else
            {
                User user = new User();

                user.Username = txt_username.Text;
                user.Name = txt_name.Text;
                user.Surname = txt_surname.Text;
                user.Password = txt_password.Text;

                //Veritabanına kayıt olur.

                this.Hide();
                Form1 form1 = new Form1();
                form1.Show();
            }
           


        }
    }
}
