namespace _20_WinForm_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txt_ad = new TextBox();
            label2 = new Label();
            cmb_universite = new ComboBox();
            label3 = new Label();
            rd_erkek = new RadioButton();
            rd_kadin = new RadioButton();
            grpbx_dersler = new GroupBox();
            checkBox6 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label4 = new Label();
            nmr_yas = new NumericUpDown();
            label5 = new Label();
            rch_adres = new RichTextBox();
            label6 = new Label();
            msk_telefon = new MaskedTextBox();
            lst_ogrenciler = new ListBox();
            btn_kaydet = new Button();
            label7 = new Label();
            dt_dogumTarihi = new DateTimePicker();
            lstvw_ogrenciler = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            grpbx_dersler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nmr_yas).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 45);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 0;
            label1.Text = "AD SOYAD:";
            // 
            // txt_ad
            // 
            txt_ad.Location = new Point(134, 42);
            txt_ad.Name = "txt_ad";
            txt_ad.Size = new Size(170, 23);
            txt_ad.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(51, 90);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 2;
            label2.Text = "ÜNİVERSİTE:";
            // 
            // cmb_universite
            // 
            cmb_universite.FormattingEnabled = true;
            cmb_universite.Items.AddRange(new object[] { "Boğaziçi", "ODTÜ", "Yıldız Teknik", "Marmara", "Gazi", "Hacettepe" });
            cmb_universite.Location = new Point(134, 87);
            cmb_universite.Name = "cmb_universite";
            cmb_universite.Size = new Size(170, 23);
            cmb_universite.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 137);
            label3.Name = "label3";
            label3.Size = new Size(58, 15);
            label3.TabIndex = 4;
            label3.Text = "CİNSİYET:";
            // 
            // rd_erkek
            // 
            rd_erkek.AutoSize = true;
            rd_erkek.Location = new Point(145, 136);
            rd_erkek.Name = "rd_erkek";
            rd_erkek.Size = new Size(53, 19);
            rd_erkek.TabIndex = 5;
            rd_erkek.TabStop = true;
            rd_erkek.Text = "Erkek";
            rd_erkek.UseVisualStyleBackColor = true;
            // 
            // rd_kadin
            // 
            rd_kadin.AutoSize = true;
            rd_kadin.Location = new Point(245, 137);
            rd_kadin.Name = "rd_kadin";
            rd_kadin.Size = new Size(55, 19);
            rd_kadin.TabIndex = 6;
            rd_kadin.TabStop = true;
            rd_kadin.Text = "Kadın";
            rd_kadin.UseVisualStyleBackColor = true;
            // 
            // grpbx_dersler
            // 
            grpbx_dersler.Controls.Add(checkBox6);
            grpbx_dersler.Controls.Add(checkBox5);
            grpbx_dersler.Controls.Add(checkBox4);
            grpbx_dersler.Controls.Add(checkBox3);
            grpbx_dersler.Controls.Add(checkBox2);
            grpbx_dersler.Controls.Add(checkBox1);
            grpbx_dersler.Location = new Point(51, 175);
            grpbx_dersler.Name = "grpbx_dersler";
            grpbx_dersler.Size = new Size(253, 121);
            grpbx_dersler.TabIndex = 7;
            grpbx_dersler.TabStop = false;
            grpbx_dersler.Text = "DERSLER";
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(130, 96);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(59, 19);
            checkBox6.TabIndex = 5;
            checkBox6.Text = "UNITY";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(24, 96);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(50, 19);
            checkBox5.TabIndex = 4;
            checkBox5.Text = ".NET";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(130, 64);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(51, 19);
            checkBox4.TabIndex = 3;
            checkBox4.Text = "JAVA";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(24, 64);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(73, 19);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "PYTHON";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(130, 30);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(47, 19);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "SQL";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(24, 30);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(41, 19);
            checkBox1.TabIndex = 0;
            checkBox1.Text = "C#";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(361, 45);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 8;
            label4.Text = "YAŞ:";
            // 
            // nmr_yas
            // 
            nmr_yas.Location = new Point(459, 42);
            nmr_yas.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nmr_yas.Name = "nmr_yas";
            nmr_yas.Size = new Size(200, 23);
            nmr_yas.TabIndex = 9;
            nmr_yas.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(361, 90);
            label5.Name = "label5";
            label5.Size = new Size(45, 15);
            label5.TabIndex = 10;
            label5.Text = "ADRES:";
            // 
            // rch_adres
            // 
            rch_adres.Location = new Point(460, 87);
            rch_adres.Name = "rch_adres";
            rch_adres.Size = new Size(199, 69);
            rch_adres.TabIndex = 11;
            rch_adres.Text = "";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(359, 180);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 12;
            label6.Text = "TELEFON:";
            // 
            // msk_telefon
            // 
            msk_telefon.Location = new Point(460, 175);
            msk_telefon.Mask = "(999) 000-0000";
            msk_telefon.Name = "msk_telefon";
            msk_telefon.Size = new Size(199, 23);
            msk_telefon.TabIndex = 13;
            // 
            // lst_ogrenciler
            // 
            lst_ogrenciler.FormattingEnabled = true;
            lst_ogrenciler.Location = new Point(689, 40);
            lst_ogrenciler.Name = "lst_ogrenciler";
            lst_ogrenciler.Size = new Size(253, 244);
            lst_ogrenciler.TabIndex = 14;
            // 
            // btn_kaydet
            // 
            btn_kaydet.Location = new Point(459, 260);
            btn_kaydet.Name = "btn_kaydet";
            btn_kaydet.Size = new Size(200, 30);
            btn_kaydet.TabIndex = 15;
            btn_kaydet.Text = "KAYDET";
            btn_kaydet.UseVisualStyleBackColor = true;
            btn_kaydet.Click += btn_kaydet_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(361, 221);
            label7.Name = "label7";
            label7.Size = new Size(92, 15);
            label7.TabIndex = 16;
            label7.Text = "DOĞUM TARİHİ:";
            // 
            // dt_dogumTarihi
            // 
            dt_dogumTarihi.Location = new Point(459, 215);
            dt_dogumTarihi.Name = "dt_dogumTarihi";
            dt_dogumTarihi.Size = new Size(200, 23);
            dt_dogumTarihi.TabIndex = 17;
            // 
            // lstvw_ogrenciler
            // 
            lstvw_ogrenciler.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7, columnHeader8 });
            lstvw_ogrenciler.Location = new Point(51, 371);
            lstvw_ogrenciler.Name = "lstvw_ogrenciler";
            lstvw_ogrenciler.Size = new Size(891, 168);
            lstvw_ogrenciler.TabIndex = 18;
            lstvw_ogrenciler.UseCompatibleStateImageBehavior = false;
            lstvw_ogrenciler.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "AD SOYAD";
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "ÜNİVERSİTE";
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "CİNSİYET";
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "YAŞ";
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "ADRES";
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "TELEFON";
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "DOĞUM TARİHİ";
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "DERSLER";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1101, 574);
            Controls.Add(lstvw_ogrenciler);
            Controls.Add(dt_dogumTarihi);
            Controls.Add(label7);
            Controls.Add(btn_kaydet);
            Controls.Add(lst_ogrenciler);
            Controls.Add(msk_telefon);
            Controls.Add(label6);
            Controls.Add(rch_adres);
            Controls.Add(label5);
            Controls.Add(nmr_yas);
            Controls.Add(label4);
            Controls.Add(grpbx_dersler);
            Controls.Add(rd_kadin);
            Controls.Add(rd_erkek);
            Controls.Add(label3);
            Controls.Add(cmb_universite);
            Controls.Add(label2);
            Controls.Add(txt_ad);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            grpbx_dersler.ResumeLayout(false);
            grpbx_dersler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nmr_yas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txt_ad;
        private Label label2;
        private ComboBox cmb_universite;
        private Label label3;
        private RadioButton rd_erkek;
        private RadioButton rd_kadin;
        private GroupBox grpbx_dersler;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Label label4;
        private NumericUpDown nmr_yas;
        private Label label5;
        private RichTextBox rch_adres;
        private Label label6;
        private MaskedTextBox msk_telefon;
        private ListBox lst_ogrenciler;
        private Button btn_kaydet;
        private Label label7;
        private DateTimePicker dt_dogumTarihi;
        private ListView lstvw_ogrenciler;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
    }
}
