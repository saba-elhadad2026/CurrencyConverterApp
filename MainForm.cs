using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        private CurrencyService _service = new CurrencyService();
        private Panel pnlSidebar, pnlTopBar, pnlContent, pnlChartArea;
        private Label lblHeaderTitle, lblConvertResult, lblRateInfo, lblMinStat, lblMaxStat, lblAvgStat;
        private bool isSidebarExpanded = true;
        private Button btnToggle, btnNavRates, btnNavConvert, btnNavFav, btnNavHistory;
        private DateTimePicker dtpRatesDate, dtpHistFrom, dtpHistTo;
        private DataGridView dgvRates, dgvFavorites;
        private ComboBox cmbFrom, cmbTo, cmbHistCurrency;
        private TextBox txtAmount;
        private List<KeyValuePair<string, decimal>> currentChartPoints = new List<KeyValuePair<string, decimal>>();

        public MainForm()
        {
            InitializeComponent();
            SetupMainLayout();
            ShowRatesScreen();
        }

        private void SetupMainLayout()
        {
            this.Text = "نظام تحويل العملات - Currency Converter";
            this.Size = new Size(1050, 680);
            this.MinimumSize = new Size(850, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.FromArgb(241, 245, 249);

            pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White };
            lblHeaderTitle = new Label
            {
                Text = "أسعار العملات",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 138),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 20, 0)
            };
            pnlTopBar.Controls.Add(lblHeaderTitle);

            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(30, 41, 59) };
            btnToggle = CreateNavButton("☰   القائمة", 10);
            btnToggle.BackColor = Color.FromArgb(15, 23, 42);
            btnToggle.Click += (s, e) => ToggleSidebar();

            btnNavRates = CreateNavButton("📊   أسعار العملات", 70);
            btnNavRates.Click += (s, e) => ShowRatesScreen();

            btnNavConvert = CreateNavButton("💱   تحويل العملات", 125);
            btnNavConvert.Click += (s, e) => ShowConverterScreen();

            btnNavFav = CreateNavButton("⭐   المفضلة", 180);
            btnNavFav.Click += (s, e) => ShowFavoritesScreen();

            btnNavHistory = CreateNavButton("📈   التحليل التاريخي", 235);
            btnNavHistory.Click += (s, e) => ShowHistoryScreen();

            pnlSidebar.Controls.AddRange(new Control[] { btnToggle, btnNavRates, btnNavConvert, btnNavFav, btnNavHistory });
            pnlContent = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20), BackColor = Color.FromArgb(241, 245, 249) };

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlTopBar);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateNavButton(string text, int top)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(30, 41, 59),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(0, top),
                Size = new Size(220, 48),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 10, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void ToggleSidebar()
        {
            isSidebarExpanded = !isSidebarExpanded;
            pnlSidebar.Width = isSidebarExpanded ? 220 : 60;
            btnToggle.Text = isSidebarExpanded ? "☰   القائمة" : "☰";
            btnNavRates.Text = isSidebarExpanded ? "📊   أسعار العملات" : "📊";
            btnNavConvert.Text = isSidebarExpanded ? "💱   تحويل العملات" : "💱";
            btnNavFav.Text = isSidebarExpanded ? "⭐   المفضلة" : "⭐";
            btnNavHistory.Text = isSidebarExpanded ? "📈   التحليل التاريخي" : "📈";
        }

        private void HighlightNav(Button activeBtn, string title)
        {
            lblHeaderTitle.Text = title;
            foreach (Button b in new[] { btnNavRates, btnNavConvert, btnNavFav, btnNavHistory })
                b.BackColor = Color.FromArgb(30, 41, 59);
            activeBtn.BackColor = Color.FromArgb(37, 99, 235);
        }
        private void ShowRatesScreen()
        {
            HighlightNav(btnNavRates, "أسعار العملات مقابل الدولار الأمريكي (USD)");
            pnlContent.Controls.Clear();

            Panel pnlControls = new Panel { Dock = DockStyle.Top, Height = 55 };
            Label lblDate = new Label { Text = "اختر التاريخ:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, 15), AutoSize = true };
            dtpRatesDate = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy", Font = new Font("Segoe UI", 10), Location = new Point(100, 12), Size = new Size(140, 30), Value = new DateTime(2026, 12, 1) };
            dtpRatesDate.ValueChanged += (s, e) => LoadRatesGrid();

            Button btnImport = new Button { Text = "📂 استيراد ملفات JSON", Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(16, 185, 129), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(260, 10), Size = new Size(180, 34), Cursor = Cursors.Hand };
            btnImport.FlatAppearance.BorderSize = 0;
            btnImport.Click += (s, e) =>
            {
                using (OpenFileDialog ofd = new OpenFileDialog { Filter = "JSON Files (*.json)|*.json", Multiselect = true })
                {
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        _service.LoadJsonFiles(ofd.FileNames);
                        LoadRatesGrid();
                        MessageBox.Show($"تم استيراد {ofd.FileNames.Length} ملف بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            };

            pnlControls.Controls.AddRange(new Control[] { lblDate, dtpRatesDate, btnImport });

            dgvRates = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Font = new Font("Segoe UI", 10) };
            dgvRates.Columns.Add("Code", "رمز العملة");
            dgvRates.Columns.Add("Name", "اسم العملة");
            dgvRates.Columns.Add("Rate", "سعر الصرف مقابل الدولار (USD)");

            pnlContent.Controls.Add(dgvRates);
            pnlContent.Controls.Add(pnlControls);
            LoadRatesGrid();
        }

        private void LoadRatesGrid()
        {
            dgvRates.Rows.Clear();
            string selectedDateStr = dtpRatesDate.Value.ToString("yyyy-MM-dd");
            var record = CurrencyService.AllDailyRates.FirstOrDefault(r => r.Date == selectedDateStr);
            if (record == null)
            {
                MessageBox.Show("لا توجد بيانات للتاريخ المختار (" + dtpRatesDate.Value.ToString("dd-MM-yyyy") + ").", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            foreach (var item in record.Rates)
            {
                string cName = CurrencyService.CurrencyNames.ContainsKey(item.Key) ? CurrencyService.CurrencyNames[item.Key] : item.Key;
                dgvRates.Rows.Add(item.Key, cName, item.Value.ToString("0.####"));
            }
        }

        private void ShowConverterScreen(string presetFrom = "USD", string presetTo = "ILS")
        {
            HighlightNav(btnNavConvert, "تحويل العملات الفوري");
            pnlContent.Controls.Clear();

            Panel card = new Panel { Size = new Size(560, 380), Location = new Point(40, 20), BackColor = Color.White };
            Label lblAmt = new Label { Text = "المبلغ المراد تحويله:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(30, 25), AutoSize = true };
            txtAmount = new TextBox { Font = new Font("Segoe UI", 12), Location = new Point(30, 52), Size = new Size(490, 32), Text = "100" };
            txtAmount.TextChanged += (s, e) => PerformConversion();

            Label lblFrom = new Label { Text = "من عملة:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(30, 100), AutoSize = true };
            cmbFrom = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Location = new Point(30, 127), Size = new Size(200, 32) };

            Button btnSwap = new Button { Text = "⇄ تبديل", Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(226, 232, 240), FlatStyle = FlatStyle.Flat, Location = new Point(240, 126), Size = new Size(75, 32), Cursor = Cursors.Hand };
            btnSwap.FlatAppearance.BorderSize = 0;

            Label lblTo = new Label { Text = "إلى عملة:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(325, 100), AutoSize = true };
            cmbTo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 11), Location = new Point(325, 127), Size = new Size(195, 32) };

            var codes = CurrencyService.CurrencyNames.Keys.ToArray();
            cmbFrom.Items.AddRange(codes);
            cmbTo.Items.AddRange(codes);
            cmbFrom.SelectedItem = presetFrom;
            cmbTo.SelectedItem = presetTo;

            cmbFrom.SelectedIndexChanged += (s, e) => PerformConversion();
            cmbTo.SelectedIndexChanged += (s, e) => PerformConversion();
            btnSwap.Click += (s, e) => { var t = cmbFrom.SelectedItem; cmbFrom.SelectedItem = cmbTo.SelectedItem; cmbTo.SelectedItem = t; };

            lblConvertResult = new Label { Text = "0.00", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74), Location = new Point(30, 185), Size = new Size(490, 45), TextAlign = ContentAlignment.MiddleCenter, BackColor = Color.FromArgb(240, 253, 244) };
            lblRateInfo = new Label { Text = "", Font = new Font("Segoe UI", 9.5f), ForeColor = Color.DimGray, Location = new Point(30, 240), Size = new Size(490, 25), TextAlign = ContentAlignment.MiddleCenter };

            Button btnAddFav = new Button { Text = "⭐ إضافة هذا الزوج إلى المفضلة", Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(245, 158, 11), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(30, 290), Size = new Size(490, 40), Cursor = Cursors.Hand };
            btnAddFav.FlatAppearance.BorderSize = 0;
            btnAddFav.Click += (s, e) =>
            {
                string f = cmbFrom.SelectedItem?.ToString();
                string t = cmbTo.SelectedItem?.ToString();
                if (_service.AddFavorite(f, t))
                    MessageBox.Show($"تمت إضافة الزوج ({f} → {t}) إلى المفضلة!", "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("هذا الزوج موجود بالفعل أو العملتان متطابقتان.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            };

            card.Controls.AddRange(new Control[] { lblAmt, txtAmount, lblFrom, cmbFrom, btnSwap, lblTo, cmbTo, lblConvertResult, lblRateInfo, btnAddFav });
            pnlContent.Controls.Add(card);
            PerformConversion();
        }

        private void PerformConversion()
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount < 0)
            {
                lblConvertResult.Text = "يرجى إدخال مبلغ صحيح";
                lblRateInfo.Text = "";
                return;
            }
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();
            string latestDate = CurrencyService.AllDailyRates.Count > 0 ? CurrencyService.AllDailyRates.Last().Date : "2026-12-05";
            decimal converted = _service.Convert(amount, from, to, latestDate);
            decimal unitRate = _service.Convert(1m, from, to, latestDate);
            lblConvertResult.Text = $"{amount} {from}  =  {converted:0.####} {to}";
            lblRateInfo.Text = $"سعر الصرف المعتمد ({latestDate}):  1 {from} = {unitRate:0.####} {to}";
        }

        private void ShowFavoritesScreen()
        {
            HighlightNav(btnNavFav, "أزواج العملات المفضلة (انقر مرتين للتحويل الفوري)");
            pnlContent.Controls.Clear();

            dgvFavorites = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, AllowUserToAddRows = false, ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Font = new Font("Segoe UI", 11) };
            dgvFavorites.Columns.Add("FromCol", "العملة المصدر (من)");
            dgvFavorites.Columns.Add("ToCol", "العملة الهدف (إلى)");

            foreach (var fav in CurrencyService.Favorites)
                dgvFavorites.Rows.Add(fav.FromCurrency, fav.ToCurrency);

            dgvFavorites.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    ShowConverterScreen(dgvFavorites.Rows[e.RowIndex].Cells[0].Value.ToString(), dgvFavorites.Rows[e.RowIndex].Cells[1].Value.ToString());
            };
            pnlContent.Controls.Add(dgvFavorites);
        }

        private void ShowHistoryScreen()
        {
            HighlightNav(btnNavHistory, "التحليل التاريخي لأسعار الصرف مقابل الدولار (USD)");
            pnlContent.Controls.Clear();

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 60 };
            Label lblCur = new Label { Text = "العملة:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(10, 18), AutoSize = true };
            cmbHistCurrency = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Location = new Point(65, 14), Size = new Size(100, 30) };
            cmbHistCurrency.Items.AddRange(CurrencyService.CurrencyNames.Keys.Where(k => k != "USD").ToArray());
            cmbHistCurrency.SelectedItem = "ILS";

            Label lblF = new Label { Text = "من:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(185, 18), AutoSize = true };
            dtpHistFrom = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy", Location = new Point(215, 14), Size = new Size(125, 30), Value = new DateTime(2026, 12, 1) };

            Label lblT = new Label { Text = "إلى:", Font = new Font("Segoe UI", 10, FontStyle.Bold), Location = new Point(355, 18), AutoSize = true };
            dtpHistTo = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy", Location = new Point(390, 14), Size = new Size(125, 30), Value = new DateTime(2026, 12, 5) };

            Button btnAnalyze = new Button { Text = "عرض التحليل", Font = new Font("Segoe UI", 10, FontStyle.Bold), BackColor = Color.FromArgb(37, 99, 235), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Location = new Point(530, 12), Size = new Size(120, 34), Cursor = Cursors.Hand };
            btnAnalyze.FlatAppearance.BorderSize = 0;
            btnAnalyze.Click += (s, e) => UpdateHistoricalChart();

            pnlTop.Controls.AddRange(new Control[] { lblCur, cmbHistCurrency, lblF, dtpHistFrom, lblT, dtpHistTo, btnAnalyze });

            Panel pnlStats = new Panel { Dock = DockStyle.Bottom, Height = 65, BackColor = Color.White };
            lblMinStat = new Label { Text = "أدنى سعر: -", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(220, 38, 38), Location = new Point(30, 20), AutoSize = true };
            lblMaxStat = new Label { Text = "أعلى سعر: -", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(22, 163, 74), Location = new Point(260, 20), AutoSize = true };
            lblAvgStat = new Label { Text = "المتوسط: -", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(37, 99, 235), Location = new Point(500, 20), AutoSize = true };
            pnlStats.Controls.AddRange(new Control[] { lblMinStat, lblMaxStat, lblAvgStat });

            pnlChartArea = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            pnlChartArea.Paint += PnlChartArea_Paint;
            pnlChartArea.Resize += (s, e) => pnlChartArea.Invalidate();

            pnlContent.Controls.Add(pnlChartArea);
            pnlContent.Controls.Add(pnlStats);
            pnlContent.Controls.Add(pnlTop);
            UpdateHistoricalChart();
        }

        private void UpdateHistoricalChart()
        {
            if (dtpHistFrom.Value.Date > dtpHistTo.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أصغر من أو يساوي تاريخ النهاية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string currency = cmbHistCurrency.SelectedItem.ToString();
            currentChartPoints.Clear();
            foreach (var day in CurrencyService.AllDailyRates)
            {
                if (DateTime.TryParse(day.Date, out DateTime d) && d.Date >= dtpHistFrom.Value.Date && d.Date <= dtpHistTo.Value.Date && day.Rates.ContainsKey(currency))
                    currentChartPoints.Add(new KeyValuePair<string, decimal>(d.ToString("dd-MM-yyyy"), day.Rates[currency]));
            }
            if (currentChartPoints.Count > 0)
            {
                lblMinStat.Text = $"أدنى سعر: {currentChartPoints.Min(p => p.Value):0.####}";
                lblMaxStat.Text = $"أعلى سعر: {currentChartPoints.Max(p => p.Value):0.####}";
                lblAvgStat.Text = $"المتوسط: {currentChartPoints.Average(p => p.Value):0.####}";
            }
            pnlChartArea.Invalidate();
        }

        private void PnlChartArea_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (currentChartPoints == null || currentChartPoints.Count == 0)
            {
                g.DrawString("لا توجد بيانات لعرض الرسم البياني", new Font("Segoe UI", 12), Brushes.Gray, 180, 150);
                return;
            }
            int mL = 70, mR = 50, mT = 40, mB = 60;
            int w = pnlChartArea.Width - mL - mR, h = pnlChartArea.Height - mT - mB;
            if (w <= 50 || h <= 50) return;

            decimal minVal = currentChartPoints.Min(p => p.Value), maxVal = currentChartPoints.Max(p => p.Value);
            decimal range = (maxVal - minVal) == 0 ? 0.01m : (maxVal - minVal);

            Pen axisPen = new Pen(Color.LightGray, 2);
            g.DrawLine(axisPen, mL, mT, mL, mT + h);
            g.DrawLine(axisPen, mL, mT + h, mL + w, mT + h);

            PointF[] pts = new PointF[currentChartPoints.Count];
            for (int i = 0; i < currentChartPoints.Count; i++)
            {
                float x = currentChartPoints.Count == 1 ? mL + w / 2f : mL + (i * (float)w / (currentChartPoints.Count - 1));
                float y = (mT + h - 15) - ((float)((currentChartPoints[i].Value - minVal) / range) * (h - 30));
                pts[i] = new PointF(x, y);
            }
            if (pts.Length > 1)
                using (Pen linePen = new Pen(Color.FromArgb(37, 99, 235), 3)) g.DrawLines(linePen, pts);

            Font lblFont = new Font("Segoe UI", 9, FontStyle.Bold);
            for (int i = 0; i < pts.Length; i++)
            {
                g.FillEllipse(Brushes.Crimson, pts[i].X - 5, pts[i].Y - 5, 10, 10);
                g.DrawString(currentChartPoints[i].Value.ToString("0.####"), lblFont, Brushes.Black, pts[i].X - 22, pts[i].Y - 24);
                g.DrawString(currentChartPoints[i].Key, lblFont, Brushes.DimGray, pts[i].X - 32, mT + h + 10);
            }
        }
    }
}