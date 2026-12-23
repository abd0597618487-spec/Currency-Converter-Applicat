using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class AnalysisForm : Form
    {
        private ComboBox cmbCurrency;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private Panel chartPanel;
        private Label lblStats;
        private List<KeyValuePair<DateTime, decimal>> points =
            new List<KeyValuePair<DateTime, decimal>>();

        public AnalysisForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 12);

            Label title = new Label
            {
                Text = "التحليل التاريخي",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120),
                Location = new Point(35, 20),
                AutoSize = true
            };

            Label lblCurrency = new Label { Text = "العملة:", Location = new Point(35, 82), AutoSize = true };
            cmbCurrency = new ComboBox
            {
                Location = new Point(120, 76),
                Size = new Size(260, 34),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            if (AppState.Archive.Latest != null)
            {
                foreach (string code in AppState.Archive.Latest.Rates.Keys
                    .Where(c => c != "USD").OrderBy(c => c))
                    cmbCurrency.Items.Add(code + " - " + AppState.CurrencyName(code));
            }
            SelectCurrency("ILS");

            Label lblFrom = new Label { Text = "من:", Location = new Point(410, 82), AutoSize = true };
            cmbFrom = CreateDateCombo(new Point(460, 76), true);

            Label lblTo = new Label { Text = "إلى:", Location = new Point(650, 82), AutoSize = true };
            cmbTo = CreateDateCombo(new Point(700, 76), false);

            Button btnAnalyze = new Button
            {
                Text = "تحليل",
                Location = new Point(35, 128),
                Size = new Size(180, 44),
                BackColor = Color.FromArgb(20, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAnalyze.FlatAppearance.BorderSize = 0;
            btnAnalyze.Click += (s, e) => Analyze();

            chartPanel = new Panel
            {
                Location = new Point(35, 190),
                Size = new Size(830, 330),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            chartPanel.Paint += ChartPanel_Paint;

            lblStats = new Label
            {
                Location = new Point(35, 535),
                Size = new Size(830, 80),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 70, 120)
            };

            Controls.AddRange(new Control[]
            {
                title, lblCurrency, cmbCurrency, lblFrom, cmbFrom,
                lblTo, cmbTo, btnAnalyze, chartPanel, lblStats
            });

            Analyze();
        }

        private ComboBox CreateDateCombo(Point location, bool first)
        {
            ComboBox combo = new ComboBox
            {
                Location = location,
                Size = new Size(165, 34),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (DateTime date in AppState.Archive.Dates)
                combo.Items.Add(date.ToString("dd-MM-yyyy"));
            if (combo.Items.Count > 0)
                combo.SelectedIndex = first ? 0 : combo.Items.Count - 1;
            return combo;
        }

        private void SelectCurrency(string code)
        {
            for (int i = 0; i < cmbCurrency.Items.Count; i++)
            {
                if (cmbCurrency.Items[i].ToString().StartsWith(code + " "))
                {
                    cmbCurrency.SelectedIndex = i;
                    return;
                }
            }
            if (cmbCurrency.Items.Count > 0) cmbCurrency.SelectedIndex = 0;
        }

        private DateTime SelectedDate(ComboBox combo)
        {
            return DateTime.ParseExact(combo.SelectedItem.ToString(), "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture);
        }

        private void Analyze()
        {
            if (cmbCurrency.SelectedItem == null || cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                lblStats.Text = "لا توجد بيانات كافية للتحليل.";
                return;
            }

            DateTime from = SelectedDate(cmbFrom);
            DateTime to = SelectedDate(cmbTo);
            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString().Substring(0, 3);
            points = AppState.Archive.History(code, from, to);

            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات لهذه العملة في الفترة المحددة.";
                chartPanel.Invalidate();
                return;
            }

            decimal first = points.First().Value;
            decimal last = points.Last().Value;
            decimal min = points.Min(p => p.Value);
            decimal max = points.Max(p => p.Value);
            decimal avg = points.Average(p => p.Value);
            decimal change = first == 0 ? 0 : ((last - first) / first) * 100m;

            lblStats.Text =
                "الأول: " + first.ToString("0.0000") + "    الأخير: " + last.ToString("0.0000") +
                "    الأدنى: " + min.ToString("0.0000") + "    الأعلى: " + max.ToString("0.0000") +
                "\nالمتوسط: " + avg.ToString("0.0000") +
                "    نسبة التغير: " + change.ToString("0.00") + "%" +
                "    عدد الأيام: " + points.Count;

            chartPanel.Invalidate();
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (points.Count == 0)
            {
                g.DrawString("لا توجد بيانات للرسم", Font, Brushes.Gray, 30, 30);
                return;
            }

            int left = 80, right = chartPanel.Width - 40;
            int top = 35, bottom = chartPanel.Height - 55;

            decimal min = points.Min(p => p.Value);
            decimal max = points.Max(p => p.Value);
            decimal range = max - min;
            if (range == 0) range = 1;

            using (Pen axisPen = new Pen(Color.LightGray, 1))
            {
                g.DrawLine(axisPen, left, top, left, bottom);
                g.DrawLine(axisPen, left, bottom, right, bottom);
            }

            List<PointF> screenPoints = new List<PointF>();
            for (int i = 0; i < points.Count; i++)
            {
                float x = points.Count == 1
                    ? (left + right) / 2f
                    : left + (right - left) * i / (float)(points.Count - 1);
                float y = bottom - (float)((points[i].Value - min) / range) * (bottom - top);
                screenPoints.Add(new PointF(x, y));
            }

            if (screenPoints.Count > 1)
            {
                using (Pen linePen = new Pen(Color.FromArgb(20, 100, 170), 3))
                    g.DrawLines(linePen, screenPoints.ToArray());
            }

            using (Font small = new Font("Segoe UI", 9))
            {
                for (int i = 0; i < points.Count; i++)
                {
                    PointF p = screenPoints[i];
                    g.FillEllipse(Brushes.OrangeRed, p.X - 5, p.Y - 5, 10, 10);
                    g.DrawString(points[i].Value.ToString("0.0000"), small,
                        Brushes.Black, p.X - 28, p.Y - 24);
                    g.DrawString(points[i].Key.ToString("dd-MM"), small,
                        Brushes.Gray, p.X - 18, bottom + 8);
                }
            }
        }
    }
}