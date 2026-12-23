using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class FavoritesForm : Form
    {
        private ListBox list;
        private readonly Action<string, string> openConvert;

        public FavoritesForm(Action<string, string> openConvert)
        {
            this.openConvert = openConvert;

            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 12);

            Label title = new Label
            {
                Text = "المفضلة",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                Location = new Point(35, 25),
                AutoSize = true
            };

            Label sub = new Label
            {
                Text = "أزواج محفوظة مؤقتاً أثناء تشغيل البرنامج فقط",
                ForeColor = Color.Gray,
                Location = new Point(38, 78),
                AutoSize = true
            };

            list = new ListBox
            {
                Location = new Point(35, 125),
                Size = new Size(620, 360),
                Font = new Font("Segoe UI", 14),
                RightToLeft = RightToLeft.Yes
            };
            list.DoubleClick += (s, e) => UseSelected();

            Button btnUse = CreateButton("استخدام الزوج", new Point(35, 510),
                Color.FromArgb(20, 140, 90));
            btnUse.Click += (s, e) => UseSelected();

            Button btnDelete = CreateButton("حذف المحدد", new Point(265, 510),
                Color.FromArgb(200, 60, 60));
            btnDelete.Click += (s, e) =>
            {
                if (list.SelectedIndex < 0)
                {
                    MessageBox.Show("اختر زوجاً من القائمة أولاً.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AppState.Favorites.RemoveAt(list.SelectedIndex);
                RefreshList();
            };

            Button btnClear = CreateButton("مسح الكل", new Point(495, 510),
                Color.FromArgb(120, 120, 120));
            btnClear.Click += (s, e) =>
            {
                AppState.Favorites.Clear();
                RefreshList();
            };

            Controls.AddRange(new Control[] { title, sub, list, btnUse, btnDelete, btnClear });
            RefreshList();
        }

        private Button CreateButton(string text, Point location, Color color)
        {
            Button btn = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(210, 48),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void RefreshList()
        {
            list.Items.Clear();
            foreach (Tuple<string, string> pair in AppState.Favorites.Pairs)
            {
                list.Items.Add(pair.Item1 + " (" + AppState.CurrencyName(pair.Item1) + ")  ←  " +
                               pair.Item2 + " (" + AppState.CurrencyName(pair.Item2) + ")");
            }

            if (list.Items.Count == 0)
                list.Items.Add("لا توجد عناصر في المفضلة بعد. أضف زوجاً من شاشة التحويل.");
        }

        private void UseSelected()
        {
            int index = list.SelectedIndex;
            if (index < 0 || index >= AppState.Favorites.Pairs.Count)
            {
                MessageBox.Show("اختر زوجاً من القائمة أولاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Tuple<string, string> pair = AppState.Favorites.Pairs[index];
            openConvert(pair.Item1, pair.Item2);
        }
    }
}