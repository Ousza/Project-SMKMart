using System;
using System.IO;
using System.Windows.Forms;

namespace SMKMart2
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void buttonlogin_Click(object sender, EventArgs e)
        {
            string inputUser = txtUsername.Text.Trim();
            string inputPw = txtPassword.Text.Trim();
            string namaFile = "User.txt";

            if (!File.Exists(namaFile))
            {
                MessageBox.Show("File User.txt tidak ditemukan!");
                return;
            }

            bool ketemu = false;
            string roleAktif = "";

            foreach (string baris in File.ReadAllLines(namaFile))
            {
                if (string.IsNullOrWhiteSpace(baris)) continue;

                string[] data = baris.Split(',');
                if (data.Length >= 3)
                {
                    string userDiFile = data[0].Trim();
                    string pwDiFile = data[1].Trim();
                    string roleDiFile = data[2].Trim().ToLower();

                    if (userDiFile == inputUser && pwDiFile == inputPw)
                    {
                        ketemu = true;
                        roleAktif = roleDiFile;
                        break;
                    }
                }
            }

            if (ketemu)
            {
                MessageBox.Show($"Login Berhasil sebagai {roleAktif.ToUpper()}!");

                if (roleAktif == "admin")
                {
                    FormAdmin admin = new FormAdmin(inputUser); // Ganti jika nama form adminmu berbeda
                    admin.Show();
                }
                else if (roleAktif == "kasir")
                {
                    FormKasir kasir = new FormKasir(inputUser);
                    kasir.Show();
                }
                else if (roleAktif == "gudang")
                {
                    FormGudang gudang = new FormGudang(inputUser);
                    gudang.Show();
                }
                else
                {
                    MessageBox.Show("Role tidak dikenali!");
                    return;
                }

                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau Password salah!");
            }
        }
    }
}
