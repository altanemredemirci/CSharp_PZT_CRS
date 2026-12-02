namespace _20_WinForm_1
{
    public partial class Form1 : Form
    {
        string username = "altanemre";
        string password = "123";
        public Form1() //Constructor Metot
        {
            InitializeComponent(); //Form içindeki tools yükler.
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txt_username.Text;
            string sifre = txt_password.Text;

            if (kullaniciAdi == username && password == sifre)
            {
                MessageBox.Show($"Merhaba {kullaniciAdi}");

                this.Hide();

                AnaForm anaForm = new AnaForm();
                anaForm.Show();
            }
            else
            {
                MessageBox.Show("Hatalı Giriş");
            }

            /*
             Kullanıcı Kayıt:
            Ad,Soyad,kullanıcıadı,şifre
             
             */

        }

        private void lnk_register_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            Register register = new Register();
            register.Show();

        }
    }
}
