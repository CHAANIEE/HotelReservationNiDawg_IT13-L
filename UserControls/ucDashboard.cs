using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using hotelReservation.Data;

namespace hotelReservation.UserControls
{
    public partial class ucDashboard : UserControl
    {
        // Colours used across the dashboard, matching the rest of the app
        private static readonly Color Forest = Color.FromArgb(30, 57, 50);
        private static readonly Color Green = Color.FromArgb(0, 98, 65);
        private static readonly Color Blue = Color.FromArgb(52, 103, 140);
        private static readonly Color Gold = Color.FromArgb(203, 162, 88);
        private static readonly Color DarkGold = Color.FromArgb(150, 108, 42);
        private static readonly Color Red = Color.FromArgb(176, 74, 62);
        private static readonly Color Teal = Color.FromArgb(70, 140, 125);
        private static readonly Color Cream = Color.FromArgb(247, 245, 240);
        private static readonly Color CardColor = Color.White;
        private static readonly Color Outline = Color.FromArgb(225, 222, 214);
        private static readonly Color Ink = Color.FromArgb(45, 55, 50);
        private static readonly Color Muted = Color.FromArgb(110, 120, 115);
        private static readonly Color TileGreen = Color.FromArgb(232, 242, 237);
        private static readonly Color TileGold = Color.FromArgb(250, 244, 232);
        private static readonly Color TileNeutral = Color.FromArgb(244, 242, 236);
        private static readonly Color SecondaryButton = Color.FromArgb(235, 232, 224);
        private static readonly Color HeaderText = Color.FromArgb(200, 215, 205);
        private static readonly Color WarningText = Color.FromArgb(240, 170, 150);
        private static readonly Color ChartBar = Color.FromArgb(170, 200, 185);

        private const int ActivityRows = 5;

        private Label[] _roomValues;
        private ProgressBar _occupancyBar;
        private Label _lblUpdated;
        private Label _lblTodayRevenue;
        private Label _lblMonthRevenue;
        private RevenueChart _chart;
        private Label _lblArrivals;
        private Label _lblInHouse;
        private Label _lblDepartures;
        private Label _lblReservationCount;
        private Panel[] _activityDots;
        private Label[] _activityTexts;
        private Label[] _activityTimes;

        public event Action<string> NavigationRequested;

        public ucDashboard()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BuildLayout();
        }

        private bool _hasLoaded;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // First load: runs when the dashboard is first displayed
            if (!DesignMode)
            {
                LoadDashboardData();
                _hasLoaded = true;
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            // Later loads: refresh when a hidden dashboard is shown again
            if (_hasLoaded && Visible)
                LoadDashboardData();
        }

        // ---------- Layout ----------

        private void BuildLayout()
        {
            BackColor = Cream;
            Font = new Font("Segoe UI", 9F);

            // Enable scrolling
            AutoScroll = true;
            AutoScrollMinSize = new Size(0, 760);
            AutoScrollMargin = new Size(0, 20);

            BuildHeader();
            BuildRoomCards();
            BuildRevenueSection();
            BuildGlanceSection();
            BuildActivitySection();
            BuildQuickActionSection();
        }

        private void BuildHeader()
        {
            int hour = DateTime.Now.Hour;
            string greeting = hour < 12 ? "Good morning" : hour < 18 ? "Good afternoon" : "Good evening";

            Panel header = CreatePanel(new Rectangle(20, 20, 860, 80), Forest);
            header.Controls.Add(CreateText(greeting, 20F, FontStyle.Bold, Color.White, 22, 10));
            header.Controls.Add(CreateText("Here's how Lumina Hotel is doing today  |  " +
                DateTime.Today.ToString("dddd, MMMM dd, yyyy"), 10F, FontStyle.Regular, HeaderText, 24, 46));

            _lblUpdated = new Label
            {
                Location = new Point(560, 22),
                Size = new Size(276, 20),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = HeaderText,
                Text = "Loading..."
            };
            header.Controls.Add(_lblUpdated);
            header.Controls.Add(CreatePanel(new Rectangle(0, 76, 860, 4), Gold));

            Controls.Add(header);
        }

        private void BuildRoomCards()
        {
            string[] titles = { "TOTAL ROOMS", "AVAILABLE", "OCCUPIED", "RESERVED", "UNAVAILABLE", "OCCUPANCY" };
            string[] captions = { "All rooms", "Ready to book", "Guests in-house", "Held for arrivals", "Not ready to sell", null };
            Color[] accents = { Forest, Green, Blue, Gold, Red, Teal };

            _roomValues = new Label[titles.Length];

            for (int i = 0; i < titles.Length; i++)
            {
                Panel card = CreateCard(new Rectangle(20 + i * 145, 112, 134, 92));
                card.Controls.Add(CreatePanel(new Rectangle(0, 0, 134, 4), accents[i]));
                card.Controls.Add(CreateText(titles[i], 8F, FontStyle.Bold, Muted, 14, 14));

                _roomValues[i] = CreateText("0", 22F, FontStyle.Bold, Ink, 14, 30);
                card.Controls.Add(_roomValues[i]);

                if (captions[i] != null)
                {
                    card.Controls.Add(CreateText(captions[i], 8F, FontStyle.Regular, Muted, 14, 68));
                }
                else
                {
                    _occupancyBar = new ProgressBar
                    {
                        Location = new Point(14, 72),
                        Size = new Size(106, 8),
                        Minimum = 0,
                        Maximum = 100
                    };
                    card.Controls.Add(_occupancyBar);
                }

                Controls.Add(card);
            }
        }

        private void BuildRevenueSection()
        {
            Panel section = CreateCard(new Rectangle(20, 218, 420, 190));
            section.Controls.Add(CreateText("Revenue", 11F, FontStyle.Bold, Forest, 18, 12));

            Panel todayTile = CreateTile(new Rectangle(18, 40, 186, 52), TileGreen, "TODAY", out _lblTodayRevenue);
            Panel monthTile = CreateTile(new Rectangle(216, 40, 186, 52), TileGold, "THIS MONTH", out _lblMonthRevenue);
            _lblTodayRevenue.ForeColor = Green;
            _lblMonthRevenue.ForeColor = DarkGold;

            section.Controls.Add(todayTile);
            section.Controls.Add(monthTile);
            section.Controls.Add(CreateText("Last 7 days", 8F, FontStyle.Regular, Muted, 18, 100));

            _chart = new RevenueChart { Location = new Point(18, 118), Size = new Size(384, 62) };
            section.Controls.Add(_chart);

            Controls.Add(section);
        }

        private void BuildGlanceSection()
        {
            Panel section = CreateCard(new Rectangle(455, 218, 425, 190));
            section.Controls.Add(CreateText("Today at a Glance", 11F, FontStyle.Bold, Forest, 18, 12));

            _lblArrivals = AddCountTile(section, 18, "Arrivals today", Green);
            _lblInHouse = AddCountTile(section, 151, "In-house now", Blue);
            _lblDepartures = AddCountTile(section, 284, "Departures today", Gold);

            _lblReservationCount = CreateText("Reservations on record: 0", 9F, FontStyle.Regular, Muted, 18, 146);
            section.Controls.Add(_lblReservationCount);

            Controls.Add(section);
        }

        private void BuildActivitySection()
        {
            Panel section = CreateCard(new Rectangle(20, 422, 560, 168));
            section.Controls.Add(CreateText("Recent Activity", 11F, FontStyle.Bold, Forest, 18, 12));

            _activityDots = new Panel[ActivityRows];
            _activityTexts = new Label[ActivityRows];
            _activityTimes = new Label[ActivityRows];

            for (int i = 0; i < ActivityRows; i++)
            {
                int y = 44 + i * 24;

                _activityDots[i] = CreateDot(new Point(18, y + 6));

                _activityTexts[i] = new Label
                {
                    Location = new Point(34, y),
                    Size = new Size(380, 20),
                    AutoSize = false,
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9.5F),
                    ForeColor = Ink,
                    Text = i == 0 ? "Loading..." : ""
                };

                _activityTimes[i] = new Label
                {
                    Location = new Point(420, y),
                    Size = new Size(122, 20),
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Muted
                };

                section.Controls.Add(_activityDots[i]);
                section.Controls.Add(_activityTexts[i]);
                section.Controls.Add(_activityTimes[i]);
            }

            Controls.Add(section);
        }

        private void BuildQuickActionSection()
        {
            Panel section = CreateCard(new Rectangle(595, 422, 285, 168));
            section.Controls.Add(CreateText("Quick Actions", 11F, FontStyle.Bold, Forest, 18, 12));

            AddQuickAction(section, "New Reservation", 44, true, "Reservations");
            AddQuickAction(section, "Manage Rooms", 86, false, "Rooms");
            AddQuickAction(section, "Manage Guests", 128, false, "Guests");

            Controls.Add(section);
        }

        private void AddQuickAction(Panel parent, string text, int top, bool primary, string destination)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(18, top),
                Size = new Size(249, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = primary ? Green : SecondaryButton,
                ForeColor = primary ? Color.White : Forest,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.BorderColor = Outline;
            button.Click += (sender, e) => NavigationRequested?.Invoke(destination);

            parent.Controls.Add(button);
        }

        // ---------- Data ----------

        private void LoadDashboardData()
        {
            var errors = new List<string>();

            // Each section loads on its own, so one failing query does not blank the whole page
            RunSafely(LoadRoomCounts, errors);
            RunSafely(LoadRevenue, errors);
            RunSafely(LoadGlance, errors);
            RunSafely(LoadActivity, errors);

            if (errors.Count == 0)
            {
                _lblUpdated.Text = "Updated " + DateTime.Now.ToString("h:mm tt");
                _lblUpdated.ForeColor = HeaderText;
            }
            else
            {
                _lblUpdated.Text = "Some figures could not be loaded";
                _lblUpdated.ForeColor = WarningText;
                MessageBox.Show("Some dashboard figures could not be loaded. " + errors[0], "Dashboard",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void RunSafely(Action load, List<string> errors)
        {
            try
            {
                load();
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        private void LoadRoomCounts()
        {
            DataTable counts = DbHelper.GetTable(
                "SELECT COUNT(*) AS total_rooms, " +
                "COALESCE(SUM(rs.status_name IN ('AVAILABLE','READY FOR CHECK IN')),0) AS available_rooms, " +
                "COALESCE(SUM(rs.status_name='OCCUPIED'),0) AS occupied_rooms, " +
                "COALESCE(SUM(rs.status_name='RESERVED'),0) AS reserved_rooms, " +
                "COALESCE(SUM(rs.status_name IN ('UNDER MAINTENANCE','OUT OF SERVICE','CLEANING IN PROGRESS')),0) AS unavailable_rooms " +
                "FROM rooms r LEFT JOIN room_status rs ON rs.room_status_id = r.room_status_id");

            DataRow row = counts.Rows[0];

            int total = Convert.ToInt32(row["total_rooms"]);
            int available = Convert.ToInt32(row["available_rooms"]);
            int occupied = Convert.ToInt32(row["occupied_rooms"]);
            int reserved = Convert.ToInt32(row["reserved_rooms"]);
            int unavailable = Convert.ToInt32(row["unavailable_rooms"]);
            int occupancy = total == 0 ? 0 : (int)Math.Round(occupied * 100.0 / total);

            _roomValues[0].Text = total.ToString("N0");
            _roomValues[1].Text = available.ToString("N0");
            _roomValues[2].Text = occupied.ToString("N0");
            _roomValues[3].Text = reserved.ToString("N0");
            _roomValues[4].Text = unavailable.ToString("N0");
            _roomValues[5].Text = occupancy + "%";
            _occupancyBar.Value = Math.Min(100, occupancy);
        }

        private void LoadRevenue()
        {
            object month = DbHelper.Scalar(
                "SELECT COALESCE(SUM(amount),0) FROM payments " +
                "WHERE YEAR(paid_at) = YEAR(CURDATE()) AND MONTH(paid_at) = MONTH(CURDATE())");

            DataTable daily = DbHelper.GetTable(
                "SELECT DATE(paid_at) AS pay_date, COALESCE(SUM(amount),0) AS total " +
                "FROM payments WHERE paid_at >= CURDATE() - INTERVAL 6 DAY " +
                "GROUP BY DATE(paid_at)");

            var totalByDay = new Dictionary<DateTime, decimal>();
            foreach (DataRow row in daily.Rows)
                totalByDay[Convert.ToDateTime(row["pay_date"]).Date] = Convert.ToDecimal(row["total"]);

            var values = new decimal[7];
            var labels = new string[7];

            for (int i = 0; i < 7; i++)
            {
                DateTime day = DateTime.Today.AddDays(i - 6);
                decimal total;
                values[i] = totalByDay.TryGetValue(day, out total) ? total : 0m;
                labels[i] = day.ToString("ddd");
            }

            // Today is the last value in the seven-day series
            _lblTodayRevenue.Text = FormatPeso(values[6]);
            _lblMonthRevenue.Text = FormatPeso(Convert.ToDecimal(month));
            _chart.SetData(values, labels);
        }

        private void LoadGlance()
        {
            DataTable counts = DbHelper.GetTable(
                "SELECT COALESCE(SUM((status = 'Confirmed') AND (check_in_date = CURDATE())), 0) AS arrivals, " +
                "COALESCE(SUM(status = 'CheckedIn'), 0) AS in_house, " +
                "COALESCE(SUM((status = 'CheckedIn') AND (check_out_date = CURDATE())), 0) AS departures, " +
                "COUNT(*) AS total " +
                "FROM reservations");

            DataRow row = counts.Rows[0];

            _lblArrivals.Text = Convert.ToInt32(row["arrivals"]).ToString("N0");
            _lblInHouse.Text = Convert.ToInt32(row["in_house"]).ToString("N0");
            _lblDepartures.Text = Convert.ToInt32(row["departures"]).ToString("N0");
            _lblReservationCount.Text = "Reservations on record: " + Convert.ToInt64(row["total"]).ToString("N0");
        }

        private void LoadActivity()
        {
            DataTable activity = DbHelper.GetTable(
                "SELECT event_time, event_kind, event_text, amount FROM (" +
                "SELECT created_at AS event_time, 'Reservation' AS event_kind, " +
                "CONCAT('Reservation ', booking_ref, ' created') AS event_text, 0 AS amount " +
                "FROM reservations WHERE created_at IS NOT NULL " +
                "UNION ALL " +
                "SELECT actual_check_in, 'Check-in', CONCAT('Guest checked in (', booking_ref, ')'), 0 " +
                "FROM reservations WHERE actual_check_in IS NOT NULL " +
                "UNION ALL " +
                "SELECT actual_check_out, 'Check-out', CONCAT('Guest checked out (', booking_ref, ')'), 0 " +
                "FROM reservations WHERE actual_check_out IS NOT NULL " +
                "UNION ALL " +
                "SELECT cancelled_at, 'Cancelled', CONCAT('Reservation ', booking_ref, ' cancelled'), 0 " +
                "FROM reservations WHERE cancelled_at IS NOT NULL " +
                "UNION ALL " +
                "SELECT paid_at, 'Payment', CONCAT('Payment received (', method, ')'), amount " +
                "FROM payments WHERE paid_at IS NOT NULL" +
                ") recent ORDER BY event_time DESC LIMIT " + ActivityRows);

            for (int i = 0; i < ActivityRows; i++)
            {
                if (i >= activity.Rows.Count)
                {
                    _activityDots[i].Visible = false;
                    _activityTexts[i].Text = i == 0 ? "No recent activity yet" : "";
                    _activityTimes[i].Text = "";
                    continue;
                }

                DataRow row = activity.Rows[i];
                string kind = row["event_kind"].ToString();
                string text = row["event_text"].ToString();

                if (kind == "Payment")
                    text += " - " + FormatPeso(Convert.ToDecimal(row["amount"]));

                _activityDots[i].Visible = true;
                _activityDots[i].BackColor = KindColor(kind);
                _activityTexts[i].Text = text;
                _activityTimes[i].Text = row["event_time"] == DBNull.Value
                    ? ""
                    : FormatWhen(Convert.ToDateTime(row["event_time"]));
            }
        }

        // ---------- Helpers ----------

        private static Panel CreatePanel(Rectangle bounds, Color background)
        {
            return new Panel { Bounds = bounds, BackColor = background };
        }

        // A white card with a thin outline, used for every section on the dashboard
        private static Panel CreateCard(Rectangle bounds)
        {
            var card = new Panel { Bounds = bounds, BackColor = CardColor };

            card.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Outline))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            return card;
        }

        private static Label CreateText(string text, float size, FontStyle style, Color color, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        // A small tinted box with a caption above a large amount
        private static Panel CreateTile(Rectangle bounds, Color background, string caption, out Label value)
        {
            Panel tile = CreatePanel(bounds, background);
            tile.Controls.Add(CreateText(caption, 8F, FontStyle.Bold, Muted, 12, 8));

            value = CreateText(FormatPeso(0m), 15F, FontStyle.Bold, Ink, 12, 22);
            tile.Controls.Add(value);

            return tile;
        }

        // A tile with a coloured top stripe, a large count, and a caption underneath
        private static Label AddCountTile(Panel parent, int x, string caption, Color accent)
        {
            Panel tile = CreatePanel(new Rectangle(x, 40, 123, 92), TileNeutral);
            tile.Controls.Add(CreatePanel(new Rectangle(0, 0, 123, 3), accent));

            Label value = CreateText("0", 24F, FontStyle.Bold, Ink, 12, 12);
            tile.Controls.Add(value);
            tile.Controls.Add(CreateText(caption, 8.5F, FontStyle.Regular, Muted, 12, 62));

            parent.Controls.Add(tile);
            return value;
        }

        private static Panel CreateDot(Point location)
        {
            var dot = new Panel { Location = location, Size = new Size(8, 8), BackColor = Muted };

            using (var path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, 8, 8);
                dot.Region = new Region(path);
            }

            return dot;
        }

        private static Color KindColor(string kind)
        {
            switch (kind)
            {
                case "Check-in": return Green;
                case "Check-out": return Blue;
                case "Payment": return Gold;
                case "Cancelled": return Red;
                default: return Forest;
            }
        }

        private static string FormatWhen(DateTime when)
        {
            return when.Date == DateTime.Today
                ? "Today " + when.ToString("h:mm tt")
                : when.ToString("MMM dd, h:mm tt");
        }

        private static string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }

        // Draws the last seven days of revenue as bars. Today's bar is the darkest.
        private sealed class RevenueChart : Panel
        {
            private const int LabelHeight = 16;

            private decimal[] _values = new decimal[7];
            private string[] _labels = new string[7];

            public RevenueChart()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
                BackColor = CardColor;
            }

            public void SetData(decimal[] values, string[] labels)
            {
                _values = values;
                _labels = labels;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);

                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int baseline = Height - LabelHeight;
                int plotHeight = baseline - 4;
                float slot = Width / (float)_values.Length;
                float barWidth = slot * 0.5f;
                decimal max = _values.Length == 0 ? 0m : _values.Max();

                using (var line = new Pen(Outline))
                using (var barBrush = new SolidBrush(ChartBar))
                using (var todayBrush = new SolidBrush(Green))
                using (var labelFont = new Font("Segoe UI", 8F))
                {
                    g.DrawLine(line, 0, baseline, Width, baseline);

                    for (int i = 0; i < _values.Length; i++)
                    {
                        float x = i * slot + (slot - barWidth) / 2f;
                        float height = 0f;

                        if (max > 0m && _values[i] > 0m)
                            height = Math.Max(2f, (float)(_values[i] / max) * plotHeight);

                        if (height > 0f)
                        {
                            bool today = i == _values.Length - 1;
                            g.FillRectangle(today ? todayBrush : barBrush, x, baseline - height, barWidth, height);
                        }

                        string text = i < _labels.Length && _labels[i] != null ? _labels[i] : "";
                        TextRenderer.DrawText(g, text, labelFont,
                            new Rectangle((int)(i * slot), baseline + 2, (int)slot, LabelHeight),
                            Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
                    }
                }
            }
        }

        public void SetNavigationTarget(string destination)
        {
            NavigationRequested?.Invoke(destination);
        }
    }
}