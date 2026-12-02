namespace _20_WinForm_1
{
    partial class Register
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btn_register = new Button();
            txt_password = new TextBox();
            label4 = new Label();
            txt_username = new TextBox();
            label3 = new Label();
            txt_surname = new TextBox();
            label2 = new Label();
            txt_name = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btn_register);
            groupBox1.Controls.Add(txt_password);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txt_username);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txt_surname);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txt_name);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            groupBox1.Location = new Point(32, 32);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(411, 299);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "KULLANICI KAYIT PANELİ";
            // 
            // btn_register
            // 
            btn_register.Location = new Point(138, 236);
            btn_register.Name = "btn_register";
            btn_register.Size = new Size(213, 33);
            btn_register.TabIndex = 8;
            btn_register.Text = "KAYIT OL";
            btn_register.UseVisualStyleBackColor = true;
            btn_register.Click += btn_register_Click;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(138, 185);
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(213, 29);
            txt_password.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 188);
            label4.Name = "label4";
            label4.Size = new Size(45, 21);
            label4.TabIndex = 6;
            label4.Text = "Şifre:";
            // 
            // txt_username
            // 
            txt_username.Location = new Point(138, 142);
            txt_username.Name = "txt_username";
            txt_username.Size = new Size(213, 29);
            txt_username.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(27, 145);
            label3.Name = "label3";
            label3.Size = new Size(98, 21);
            label3.TabIndex = 4;
            label3.Text = "Kullanıcı Adı:";
            // 
            // txt_surname
            // 
            txt_surname.Location = new Point(138, 100);
            txt_surname.Name = "txt_surname";
            txt_surname.Size = new Size(213, 29);
            txt_surname.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(27, 103);
            label2.Name = "label2";
            label2.Size = new Size(56, 21);
            label2.TabIndex = 2;
            label2.Text = "Soyad:";
            // 
            // txt_name
            // 
            txt_name.Location = new Point(138, 59);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(213, 29);
            txt_name.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 62);
            label1.Name = "label1";
            label1.Size = new Size(32, 21);
            label1.TabIndex = 0;
            label1.Text = "Ad:";
            // 
            // Register
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(474, 364);
            Controls.Add(groupBox1);
            Name = "Register";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Register";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Button btn_register;
        private TextBox txt_password;
        private Label label4;
        private TextBox txt_username;
        private Label label3;
        private TextBox txt_surname;
        private Label label2;
        private TextBox txt_name;
    }
}