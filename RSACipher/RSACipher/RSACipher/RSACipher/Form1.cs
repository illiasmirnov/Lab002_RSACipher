using System;
using System.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace RSACipher
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            label3.Text = "Очікування виконання...";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RSACipher();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GenerateKeys();
        }

        void GenerateKeys()
        {
            try
            {
                using (RSA rsa = RSA.Create(2048))
                {
                    textBox2.Text = Convert.ToBase64String(
                        rsa.ExportRSAPublicKey());

                    textBox3.Text = Convert.ToBase64String(
                        rsa.ExportRSAPrivateKey());

                    label3.Text = "Ключі успішно згенеровано.";
                }
            }

            catch (CryptographicException)
            {
                MessageBox.Show("Помилка генерації ключів.");
            }
        }

        void RSACipher()
        {
            string text = textBox1.Text;
            string publicKey = textBox2.Text;
            string privateKey = textBox3.Text;
            string result = "";

            if (checkBox1.Checked == true && checkBox2.Checked == true)
            {
                MessageBox.Show("Виберіть лише один режим: шифрування або дешифрування.");
            }

            else if (checkBox1.Checked == false && checkBox2.Checked == false)
            {
                MessageBox.Show("Виберіть режим: шифрування або дешифрування.");
            }

            else if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Введіть текст для обробки.");
            }

            else if (checkBox1.Checked == true)
            {
                if (string.IsNullOrWhiteSpace(publicKey))
                {
                    MessageBox.Show("Згенеруйте відкритий ключ.");
                    return;
                }

                try
                {
                    using (RSA rsa = RSA.Create())
                    {
                        rsa.ImportRSAPublicKey(
                            Convert.FromBase64String(publicKey), out _);

                        byte[] data = Encoding.UTF8.GetBytes(text);

                        int maxLength = rsa.KeySize / 8 - 66;

                        if (data.Length > maxLength)
                        {
                            MessageBox.Show(
                                "Текст перевищує допустимий розмір "
                                + maxLength + " байтів.");

                            return;
                        }

                        byte[] encryptedData = rsa.Encrypt(
                            data, RSAEncryptionPadding.OaepSHA256);

                        result = Convert.ToBase64String(encryptedData);

                        label3.Text = result;
                        textBox1.Text = result;
                    }
                }

                catch (FormatException)
                {
                    MessageBox.Show("Некоректний формат відкритого ключа.");
                }

                catch (CryptographicException)
                {
                    MessageBox.Show("Помилка шифрування.");
                }
            }

            else if (checkBox2.Checked == true)
            {
                if (string.IsNullOrWhiteSpace(privateKey))
                {
                    MessageBox.Show("Згенеруйте закритий ключ.");
                    return;
                }

                try
                {
                    using (RSA rsa = RSA.Create())
                    {
                        rsa.ImportRSAPrivateKey(
                            Convert.FromBase64String(privateKey), out _);

                        byte[] data = Convert.FromBase64String(text);

                        byte[] decryptedData = rsa.Decrypt(
                            data, RSAEncryptionPadding.OaepSHA256);

                        result = Encoding.UTF8.GetString(decryptedData);

                        label3.Text = result;
                        textBox1.Text = result;
                    }
                }

                catch (FormatException)
                {
                    MessageBox.Show("Некоректний формат тексту або ключа.");
                }

                catch (CryptographicException)
                {
                    MessageBox.Show("Помилка дешифрування. Перевірте текст та ключ.");
                }
            }
        }
    }
}