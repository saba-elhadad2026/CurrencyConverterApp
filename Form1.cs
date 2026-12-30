using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class Form1 : Form
    {
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;

        public Form1()
        {
            InitializeComponent();
            SetupLoginUI();
        }

        private void SetupLoginUI()
        {
            this.Text = "تسجيل الدخول - نظام تحويل العملات";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            Label lblTitle = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                AutoSize = false,
                Size = new Size(380, 45),
                Location = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblUser = new Label
            {
                Text = "اسم المستخدم:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(40, 85),
                AutoSize = true
            };

            txtUser = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(40, 110),
                Size = new Size(320, 30),
                Text = "Admin"
            };

            Label lblPass = new Label
            {
                Text = "كلمة المرور:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(40, 150),
                AutoSize = true
            };

            txtPass = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Location = new Point(40, 175),
                Size = new Size(320, 30),
                UseSystemPasswordChar = true,
                Text = "123"
            };

            btnLogin = new Button
            {
                Text = "دخول",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(40, 225),
                Size = new Size(320, 38),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            this.AcceptButton = btnLogin;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "Admin" && txtPass.Text == "123")
            {
                // تحميل البيانات الافتراضية عند الدخول
                CurrencyService service = new CurrencyService();
                service.LoadDefaultDataFolder();

                MainForm main = new MainForm();
                main.FormClosed += (s, args) => this.Close();
                this.Hide();
                main.Show();
            }
            else
            {
                MessageBox.Show("بيانات الدخول غير صحيحة. يرجى إدخال Admin وكلمة المرور 123.",
                    "خطأ في تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}