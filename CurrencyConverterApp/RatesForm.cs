using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class RatesForm : Form
    {
        private ComboBox cmbDate;
        private DataGridView grid;
        private Label lblInfo;

        public RatesForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 11);

            Label title = new Label
            {
                Text = "أسعار العملات",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                Location = new Point(35, 25),
                AutoSize = true
            };

            Label lblDate = new Label { Text = "التاريخ:", Location = new Point(35, 88), AutoSize = true };
            cmbDate = new ComboBox
            {
                Location = new Point(110, 82),
                Size = new Size(190, 32),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDate.SelectedIndexChanged += (s, e) => LoadGrid();

            Button btnImport = new Button
            {
                Text = "استيراد JSON",
                Location = new Point(330, 80),
                Size = new Size(170, 38),
                BackColor = Color.FromArgb(20, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += BtnImport_Click;

            lblInfo = new Label { Location = new Point(35, 132), AutoSize = true, ForeColor = Color.Gray };

            grid = new DataGridView
            {
                Location = new Point(35, 165),
                Size = new Size(760, 430),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "الرمز", Width = 150 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "العملة", Width = 300 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "لكل دولار", Width = 250 });

            Controls.AddRange(new Control[] { title, lblDate, cmbDate, btnImport, lblInfo, grid });
            RefreshDates();
        }

        private void RefreshDates()
        {
            cmbDate.Items.Clear();
            foreach (DateTime date in AppState.Archive.Dates)
                cmbDate.Items.Add(date.ToString("dd-MM-yyyy"));

            if (cmbDate.Items.Count > 0)
                cmbDate.SelectedIndex = cmbDate.Items.Count - 1;
            else
                lblInfo.Text = "لا توجد أسعار متاحة. استورد ملفات JSON أولاً.";
        }

        private void LoadGrid()
        {
            grid.Rows.Clear();
            if (cmbDate.SelectedItem == null) return;

            DateTime date = DateTime.ParseExact(cmbDate.SelectedItem.ToString(),
                "dd-MM-yyyy", System.Globalization.CultureInfo.InvariantCulture);
            ExchangeRateDay day = AppState.Archive.GetByDate(date);
            if (day == null) return;

            foreach (KeyValuePair<string, decimal> rate in day.Rates.OrderBy(r => r.Key))
            {
                grid.Rows.Add(rate.Key, AppState.CurrencyName(rate.Key), rate.Value.ToString("0.0000"));
            }

            lblInfo.Text = "عدد العملات: " + day.Rates.Count +
                           "    |    تاريخ البيانات: " + day.Date.ToString("dd-MM-yyyy");
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON Files (*.json)|*.json";
                dialog.Multiselect = true;
                dialog.Title = "اختر ملفات أسعار JSON";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    int count = AppState.Archive.ImportFiles(dialog.FileNames);
                    RefreshDates();
                    MessageBox.Show("تم استيراد " + count + " ملف بنجاح.", "استيراد الأسعار",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("فشل قراءة الملف:\n" + ex.Message, "خطأ في الاستيراد",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}