using System;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class ConvertForm : Form
    {
        private TextBox txtAmount;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Label lblResult;
        private Label lblRate;

        public ConvertForm() : this("USD", "ILS") { }

        public ConvertForm(string fromCode, string toCode)
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 12);

            Label title = new Label
            {
                Text = "تحويل العملات",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                Location = new Point(35, 25),
                AutoSize = true
            };

            string dateText = AppState.Archive.Latest == null
                ? "لا توجد أسعار متاحة"
                : "بأحدث الأسعار بتاريخ " + AppState.Archive.Latest.Date.ToString("dd-MM-yyyy");

            Label sub = new Label
            {
                Text = dateText,
                ForeColor = Color.Gray,
                Location = new Point(38, 78),
                AutoSize = true
            };

            Label lblAmount = new Label { Text = "المبلغ:", Location = new Point(35, 135), AutoSize = true };
            txtAmount = new TextBox
            {
                Location = new Point(35, 168),
                Size = new Size(300, 36),
                Font = new Font("Segoe UI", 14)
            };

            Label lblFrom = new Label { Text = "من:", Location = new Point(35, 225), AutoSize = true };
            cmbFrom = CreateCurrencyCombo(new Point(35, 258));

            Button btnSwap = new Button
            {
                Text = "⇄ تبديل",
                Location = new Point(360, 258),
                Size = new Size(110, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnSwap.Click += (s, e) =>
            {
                int temp = cmbFrom.SelectedIndex;
                cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
                cmbTo.SelectedIndex = temp;
            };

            Label lblTo = new Label { Text = "إلى:", Location = new Point(500, 225), AutoSize = true };
            cmbTo = CreateCurrencyCombo(new Point(500, 258));

            Button btnConvert = new Button
            {
                Text = "حوّل",
                Location = new Point(35, 330),
                Size = new Size(200, 50),
                BackColor = Color.FromArgb(20, 140, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.Click += BtnConvert_Click;

            Button btnFavorite = new Button
            {
                Text = "⭐ أضف للمفضلة",
                Location = new Point(260, 330),
                Size = new Size(220, 50),
                BackColor = Color.FromArgb(240, 170, 30),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.Click += BtnFavorite_Click;

            lblResult = new Label
            {
                Location = new Point(35, 420),
                Size = new Size(780, 50),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120)
            };

            lblRate = new Label
            {
                Location = new Point(35, 480),
                Size = new Size(780, 35),
                ForeColor = Color.Gray
            };

            Controls.AddRange(new Control[]
            {
                title, sub, lblAmount, txtAmount, lblFrom, cmbFrom,
                btnSwap, lblTo, cmbTo, btnConvert, btnFavorite, lblResult, lblRate
            });

            SelectCurrency(cmbFrom, fromCode);
            SelectCurrency(cmbTo, toCode);
        }

        private ComboBox CreateCurrencyCombo(Point location)
        {
            ComboBox combo = new ComboBox
            {
                Location = location,
                Size = new Size(300, 38),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 12)
            };

            if (AppState.Archive.Latest != null)
            {
                foreach (string code in AppState.Archive.Latest.Rates.Keys.OrderBy(c => c))
                    combo.Items.Add(code + " - " + AppState.CurrencyName(code));
            }
            if (combo.Items.Count > 0) combo.SelectedIndex = 0;
            return combo;
        }

        private void SelectCurrency(ComboBox combo, string code)
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i].ToString().StartsWith(code + " "))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private string SelectedCode(ComboBox combo)
        {
            return combo.SelectedItem == null ? null : combo.SelectedItem.ToString().Substring(0, 3);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount < 0)
            {
                MessageBox.Show("أدخل مبلغاً صحيحاً أكبر من أو يساوي صفر.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            try
            {
                string from = SelectedCode(cmbFrom);
                string to = SelectedCode(cmbTo);
                ExchangeRateDay latest = AppState.Archive.Latest;

                decimal result = AppState.Converter.Convert(amount, from, to, latest);
                decimal unit = AppState.Converter.UnitRate(from, to, latest);

                lblResult.Text = amount.ToString("N2") + " " + from + " = " +
                                 result.ToString("N4") + " " + to;
                lblRate.Text = "سعر الوحدة: 1 " + from + " = " + unit.ToString("0.0000") + " " + to;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFavorite_Click(object sender, EventArgs e)
        {
            string from = SelectedCode(cmbFrom);
            string to = SelectedCode(cmbTo);
            if (from == null || to == null) return;

            bool added = AppState.Favorites.Add(from, to);
            MessageBox.Show(added ? "تمت إضافة الزوج إلى المفضلة." : "هذا الزوج موجود في المفضلة مسبقاً.",
                "المفضلة", MessageBoxButtons.OK,
                added ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}