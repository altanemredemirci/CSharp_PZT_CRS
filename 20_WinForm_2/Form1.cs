namespace _20_WinForm_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmb_universite.SelectedIndex = 0;
        }

        private void btn_kaydet_Click(object sender, EventArgs e)
        {
            Ogrenci ogrenci = new Ogrenci();

            ogrenci.Universite = cmb_universite.Text;
            ogrenci.Cinsiyet = rd_erkek.Checked ? rd_erkek.Text : rd_kadin.Text;
            ogrenci.AdSoyad = txt_ad.Text;
            ogrenci.DogumTarihi = dt_dogumTarihi.Value;
            ogrenci.Adres = rch_adres.Text;
            ogrenci.Telefon = msk_telefon.Text;
            ogrenci.Yas = (int)nmr_yas.Value; //Boxing

            foreach (CheckBox item in grpbx_dersler.Controls)
            {
                if (item.Checked)
                {
                    ogrenci.Dersler.Add(item.Text);
                }
            }

            lst_ogrenciler.Items.Add(ogrenci.AdSoyad + " " + ogrenci.Cinsiyet + " " + ogrenci.Yas);

            ListViewItem lvi = new ListViewItem();

            lvi.Text = ogrenci.AdSoyad;
            lvi.SubItems.Add(ogrenci.Universite);
            lvi.SubItems.Add(ogrenci.Cinsiyet);
            lvi.SubItems.Add(ogrenci.Yas.ToString());
            lvi.SubItems.Add(ogrenci.Adres);
            lvi.SubItems.Add(ogrenci.Telefon);
            lvi.SubItems.Add(ogrenci.DogumTarihi.ToLongDateString());

            string dersler = "";
            foreach(string ders in ogrenci.Dersler)
            {
                dersler += ders + " ";
            }

            lvi.SubItems.Add(dersler);

            lstvw_ogrenciler.Items.Add(lvi);



        }
    }
}
