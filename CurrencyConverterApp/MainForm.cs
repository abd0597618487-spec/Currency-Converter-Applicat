using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class MainForm : Form
    {
        private Panel sidebar;
        private Panel content;
        private bool collapsed = false;

        public MainForm()
        {
            Text = "نظام تحويل العملات";
            Size = new Size(1150, 720);
            MinimumSize = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 11);
            BackColor = Color.FromArgb(245, 247, 250);

            sidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 235,
                BackColor = Color.FromArgb(18, 58, 95)
            };

            content = new Panel { Dock = DockStyle.Fill };

            Controls.Add(content);
            Controls.Add(sidebar);

            AddMenuButton("☰  القائمة", 15, (s, e) => ToggleSidebar());
            AddMenuButton("🏠  الرئيسية", 80, (s, e) => ShowChild(new HomeForm()));
            AddMenuButton("💱  أسعار العملات", 140, (s, e) => ShowChild(new RatesForm()));
            AddMenuButton("🔄  تحويل العملات", 200, (s, e) => ShowChild(new ConvertForm()));
            AddMenuButton("⭐  المفضلة", 260, (s, e) =>
                ShowChild(new FavoritesForm((from, to) => ShowChild(new ConvertForm(from, to)))));
            AddMenuButton("📈  التحليل التاريخي", 320, (s, e) => ShowChild(new AnalysisForm()));

            Button logout = AddMenuButton("🚪  تسجيل الخروج", 0, (s, e) =>
            {
                AppState.Favorites.Clear();
                Close();
            });
            logout.Dock = DockStyle.Bottom;

            ShowChild(new HomeForm());
        }

        private Button AddMenuButton(string text, int top, EventHandler click)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(10, top),
                Size = new Size(215, 50),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += click;
            sidebar.Controls.Add(btn);
            return btn;
        }

        private void ToggleSidebar()
        {
            collapsed = !collapsed;
            sidebar.Width = collapsed ? 70 : 235;
            foreach (Control c in sidebar.Controls)
            {
                Button btn = c as Button;
                if (btn == null) continue;
                btn.Width = sidebar.Width - 20;
                if (collapsed)
                {
                    btn.Tag = btn.Text;
                    btn.Text = btn.Text.Substring(0, 2).Trim();
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                }
                else
                {
                    if (btn.Tag != null) btn.Text = btn.Tag.ToString();
                    btn.TextAlign = ContentAlignment.MiddleRight;
                }
            }
        }

        private void ShowChild(Form child)
        {
            content.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            content.Controls.Add(child);
            child.Show();
        }
    }

    public class HomeForm : Form
    {
        public HomeForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 12);

            Label title = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                Location = new Point(40, 45),
                Size = new Size(800, 50)
            };

            string latest = AppState.Archive.Latest == null
                ? "لا توجد أسعار محملة"
                : "أحدث أسعار متاحة بتاريخ " + AppState.Archive.Latest.Date.ToString("dd-MM-yyyy") +
                  " وتشمل " + AppState.Archive.Latest.Rates.Count + " عملة.";

            Label info = new Label
            {
                Text = latest + "\n\n" +
                       "• أسعار العملات: استعراض الأسعار حسب التاريخ واستيراد ملفات JSON\n" +
                       "• تحويل العملات: تحويل مبلغ بين أي عملتين بأحدث الأسعار\n" +
                       "• المفضلة: حفظ أزواج التحويل المتكررة مؤقتاً\n" +
                       "• التحليل التاريخي: رسم بياني وإحصاءات لتغير سعر عملة مقابل الدولار",
                Location = new Point(40, 125),
                Size = new Size(820, 260),
                Font = new Font("Segoe UI", 14)
            };

            Controls.Add(title);
            Controls.Add(info);
        }
    }
}