using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;

        public LoginForm()
        {
            InitializeComponent();
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "نظام تحويل العملات - تسجيل الدخول";
            Size = new Size(460, 520);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 11);

            Label title = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                AutoSize = false,
                Size = new Size(380, 45),
                Location = new Point(35, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label subtitle = new Label
            {
                Text = "سجّل الدخول للمتابعة",
                ForeColor = Color.Gray,
                AutoSize = false,
                Size = new Size(380, 30),
                Location = new Point(35, 95),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUser = new Label { Text = "اسم المستخدم", Location = new Point(55, 155), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(55, 185), Size = new Size(335, 32) };

            Label lblPass = new Label { Text = "كلمة المرور", Location = new Point(55, 235), AutoSize = true };
            txtPassword = new TextBox
            {
                Location = new Point(55, 265),
                Size = new Size(335, 32),
                UseSystemPasswordChar = true
            };

            Button btnLogin = new Button
            {
                Text = "تسجيل الدخول",
                Location = new Point(55, 330),
                Size = new Size(335, 48),
                BackColor = Color.FromArgb(20, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13, FontStyle.Bold)
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            AcceptButton = btnLogin;
            Controls.AddRange(new Control[] { title, subtitle, lblUser, txtUsername, lblPass, txtPassword, btnLogin });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "Admin" && txtPassword.Text == "123")
            {
                Hide();
                using (MainForm main = new MainForm())
                {
                    main.ShowDialog();
                }
                txtPassword.Clear();
                Show();
                txtPassword.Focus();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
