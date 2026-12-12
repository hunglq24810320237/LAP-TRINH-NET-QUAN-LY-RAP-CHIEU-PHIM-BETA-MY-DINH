using QuanLyRapChieuPhim.BUS;
using QuanLyRapChieuPhim.DTO;
using QuanLyRapChieuPhim.GUI.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;//thư viện thay đổi vùng/quốc gia
using System.Linq;
using System.Windows.Forms;

namespace QuanLyRapChieuPhim.GUI
{
    public partial class frmTheatre : Form
    {
        int seatColumns;//Seats per row of the screening room

        List<Ticket> listSeat = new List<Ticket>();

        //dùng lưu vết các Ghế đang chọn
        List<Button> listSeatSelected = new List<Button>();

        float displayPrice = 0;//Hiện thị giá vé
        float ticketPrice = 0;//Lưu giá vé gốc
        float total = 0;//Tổng giá tiền
        float discount = 0;//Tiền được giảm
        float payment = 0;//Tiền phải trả
        int plusPoint = 0;//Số điểm tích lũy khi mua vé

        Customer customer;//lưu lại khách hàng thành viên

        ShowTimes Times;
        Movie Movie;

        public frmTheatre(ShowTimes showTimes, Movie movie)
        {
            InitializeComponent();
            // Controls that are painted by hand must be excluded from the generic theme.
            label1.Tag = Theme.Skip;
            button1.Tag = Theme.Skip;
            button4.Tag = Theme.Skip;
            Theme.Apply(this);
            StyleSeatStage();

            Times = showTimes;
            Movie = movie;
        }

        // Visual setup only: dark cinema stage, curved screen, legend and header.
        private void StyleSeatStage()
        {
            this.BackColor = SeatPainter.Stage;

            panel4.BackColor = Theme.Dark;
            lblInformation.ForeColor = Color.White;
            lblInformation.Font = Theme.MakeFont(13f, FontStyle.Bold);
            lblTime.ForeColor = Theme.Accent;
            lblTime.Font = Theme.MakeFont(10.5f, FontStyle.Regular);

            panel1.BorderStyle = BorderStyle.None;
            panel1.BackColor = SeatPainter.Stage;
            panel1.SetBounds(30, 80, 880, 74);
            panel1.Paint += PaintScreen;
            label1.BorderStyle = BorderStyle.None;
            label1.BackColor = Color.Transparent;
            label1.ForeColor = Color.FromArgb(148, 163, 184);
            label1.Font = Theme.MakeFont(9f, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.BottomCenter;

            flpSeat.BackColor = SeatPainter.Stage;
            flpSeat.Top = 166;

            panel2.BackColor = SeatPainter.Stage;
            foreach (Label l in new[] { label2, label3 })
            {
                l.ForeColor = Color.FromArgb(203, 213, 225);
                l.Font = Theme.MakeFont(11f, FontStyle.Regular);
            }
            // Legend swatches are painted as chairs, using the same state colors as the seat map.
            button1.BackColor = Theme.SeatSold;
            button4.BackColor = Theme.SeatSelected;
            foreach (Button swatch in new[] { button1, button4 })
            {
                swatch.FlatStyle = FlatStyle.Flat;
                swatch.FlatAppearance.BorderSize = 0;
                swatch.Paint += (s, e) =>
                {
                    Button sw = (Button)s;
                    using (SolidBrush back = new SolidBrush(SeatPainter.Stage))
                        e.Graphics.FillRectangle(back, sw.ClientRectangle);
                    SeatPainter.Draw(e.Graphics, sw.ClientRectangle, sw.BackColor, false, null, sw.Font);
                };
            }
            AddFreeSeatLegend();

            // Totals labels sit directly on the dark stage: use light text aligned with their value boxes.
            AlignTotalLabel(label8, lblTotal);
            AlignTotalLabel(label5, lblDiscount);
            AlignTotalLabel(label9, lblPayment);

            // Poster card: the image is zoomed to fit; without a poster a placeholder is painted.
            picFilm.BorderStyle = BorderStyle.None;
            picFilm.BackColor = Theme.DarkSoft;
            picFilm.SizeMode = PictureBoxSizeMode.Zoom;
            picFilm.Paint += PaintPosterPlaceholder;
        }

        private static void AlignTotalLabel(Label caption, Label valueBox)
        {
            caption.AutoSize = false;
            caption.BackColor = Color.Transparent;
            caption.ForeColor = Color.FromArgb(226, 232, 240);
            caption.Font = Theme.MakeFont(11f, FontStyle.Bold);
            caption.TextAlign = ContentAlignment.MiddleLeft;
            caption.SetBounds(8, valueBox.Top, Math.Max(40, valueBox.Left - 12), valueBox.Height);
        }

        // Adds a "free seat" legend item above the existing ones and shifts them down.
        private void AddFreeSeatLegend()
        {
            int step = button1.Top - button4.Top;
            int labelOffset = label3.Top - button4.Top;

            Button freeSwatch = new Button
            {
                Name = "btnLegendFree",
                Tag = Theme.Skip,
                Enabled = false,
                TabStop = false,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.SeatFree,
                Bounds = button4.Bounds
            };
            freeSwatch.FlatAppearance.BorderSize = 0;
            freeSwatch.Paint += (s, e) =>
            {
                Button sw = (Button)s;
                using (SolidBrush back = new SolidBrush(SeatPainter.Stage))
                    e.Graphics.FillRectangle(back, sw.ClientRectangle);
                SeatPainter.Draw(e.Graphics, sw.ClientRectangle, Theme.SeatFree, false, null, sw.Font);
            };

            Label freeLabel = new Label
            {
                Name = "lblLegendFree",
                Text = "Ghế trống",
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = label3.ForeColor,
                Font = label3.Font,
                Location = new Point(label3.Left, button4.Top + labelOffset)
            };

            foreach (Control c in new Control[] { button4, label3, button1, label2 })
                c.Top += step;
            panel2.Height += step;
            panel2.Controls.Add(freeSwatch);
            panel2.Controls.Add(freeLabel);
        }

        // Shown when the movie has no poster: movie title and duration on a dark card.
        private void PaintPosterPlaceholder(object sender, PaintEventArgs e)
        {
            if (picFilm.Image != null || Movie == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rectangle area = picFilm.ClientRectangle;
            using (SolidBrush back = new SolidBrush(SeatPainter.Stage))
                g.FillRectangle(back, area);
            using (System.Drawing.Drawing2D.GraphicsPath card = Theme.RoundRect(
                new RectangleF(0.5f, 0.5f, area.Width - 1f, area.Height - 1f), 12f))
            using (SolidBrush fill = new SolidBrush(Theme.DarkSoft))
            using (Pen border = new Pen(Theme.DarkHover))
            {
                g.FillPath(fill, card);
                g.DrawPath(border, card);
            }
            using (SolidBrush accent = new SolidBrush(Theme.Primary))
                g.FillRectangle(accent, 16, 20, 4, 28);

            Rectangle titleRect = new Rectangle(16, 60, area.Width - 32, area.Height - 120);
            TextRenderer.DrawText(g, Movie.Name, Theme.MakeFont(13f, FontStyle.Bold), titleRect, Color.White,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak
                | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            Rectangle timeRect = new Rectangle(16, area.Height - 52, area.Width - 32, 32);
            TextRenderer.DrawText(g, Movie.Time + " phút", Theme.MakeFont(11f, FontStyle.Regular), timeRect, Theme.Accent,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        private void PaintScreen(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int w = panel1.Width;
            int h = panel1.Height;

            PointF a = new PointF(w * 0.06f, h * 0.62f);
            PointF c1 = new PointF(w * 0.30f, h * 0.02f);
            PointF c2 = new PointF(w * 0.70f, h * 0.02f);
            PointF b = new PointF(w * 0.94f, h * 0.62f);

            // Soft light cast by the screen onto the seats.
            using (System.Drawing.Drawing2D.GraphicsPath glow = new System.Drawing.Drawing2D.GraphicsPath())
            {
                glow.AddBezier(a, c1, c2, b);
                glow.AddLine(b, new PointF(w * 0.99f, h));
                glow.AddLine(new PointF(w * 0.99f, h), new PointF(w * 0.01f, h));
                glow.CloseFigure();
                using (System.Drawing.Drawing2D.LinearGradientBrush br = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, w, h), Color.FromArgb(95, 148, 163, 184), Color.FromArgb(0, SeatPainter.Stage), 90f))
                    g.FillPath(br, glow);
            }

            using (Pen halo = new Pen(Color.FromArgb(60, 226, 232, 240), 10f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
                g.DrawBezier(halo, a, c1, c2, b);
            using (Pen edge = new Pen(Color.FromArgb(241, 245, 249), 4f) { StartCap = System.Drawing.Drawing2D.LineCap.Round, EndCap = System.Drawing.Drawing2D.LineCap.Round })
                g.DrawBezier(edge, a, c1, c2, b);
        }

        private void frmTheatre_Load(object sender, EventArgs e)
        {
            ticketPrice = Times.TicketPrice;

            lblInformation.Text = "Beta Mỹ Đình | " + Times.CinemaName + " | " + Times.MovieName;
            lblTime.Text = Times.Time.ToShortDateString() + " | "
                + Times.Time.ToShortTimeString() + " - "
                + Times.Time.AddMinutes(Movie.Time).ToShortTimeString();
            if (Movie.Poster != null && Movie.Poster.Length > 0)
            {
                try
                {
                    picFilm.Image = MovieBUS.byteArrayToImage(Movie.Poster);
                }
                catch (ArgumentException)
                {
                    // Invalid image data: keep the placeholder card.
                    picFilm.Image = null;
                }
            }
            picFilm.Invalidate();

            rdoAdult.Checked = true;
            chkCustomer.Enabled = false;
            grpLoaiVe.Enabled = false;

            LoadDataCinema(Times.CinemaName);

            ShowOrHideLablePoint();

            listSeat = TicketBUS.GetListTicketsByShowTimes(Times.ID);

            LoadSeats(listSeat);
        }

        private void LoadDataCinema(string cinemaName)
        {
            Cinema cinema = CinemaBUS.GetCinemaByName(cinemaName);
            seatColumns = cinema.SeatInRow;
        }

        private void LoadBill()
        {
            CultureInfo culture = new CultureInfo("vi-VN");
            //Đổi culture vùng quốc gia để đổi đơn vị tiền tệ 

            //Thread.CurrentThread.CurrentCulture = culture;
            //dùng thread để chuyển cả luồng đang chạy về vùng quốc gia đó

            lblTicketPrice.Text = displayPrice.ToString("c", culture);
            lblTotal.Text = total.ToString("c", culture);
            lblDiscount.Text = discount.ToString("c", culture);
            lblPayment.Text = payment.ToString("c", culture);

            //Đổi đơn vị tiền tệ
            //gán culture chỗ này thì chỉ có chỗ này sd culture này còn
            //lại sài mặc định
        }

        private static readonly System.Text.RegularExpressions.Regex SeatCode =
            new System.Text.RegularExpressions.Regex(@"^([A-Za-z]+)(\d+)$");

        // Groups tickets into rows (A, B, C...) ordered by seat number. Unparsable codes keep the DB order.
        private List<KeyValuePair<string, List<Ticket>>> BuildRows(List<Ticket> list)
        {
            var rows = new List<KeyValuePair<string, List<Ticket>>>();
            bool parsable = list.All(t => SeatCode.IsMatch(t.SeatName ?? string.Empty));
            if (parsable)
            {
                foreach (var group in list
                    .GroupBy(t => SeatCode.Match(t.SeatName).Groups[1].Value.ToUpperInvariant())
                    .OrderBy(g => g.Key.Length).ThenBy(g => g.Key, StringComparer.Ordinal))
                {
                    List<Ticket> ordered = group
                        .OrderBy(t => int.Parse(SeatCode.Match(t.SeatName).Groups[2].Value)).ToList();
                    rows.Add(new KeyValuePair<string, List<Ticket>>(group.Key, ordered));
                }
            }
            else
            {
                int perRow = seatColumns > 0 ? seatColumns : 10;
                for (int i = 0; i < list.Count; i += perRow)
                    rows.Add(new KeyValuePair<string, List<Ticket>>(string.Empty, list.Skip(i).Take(perRow).ToList()));
            }
            return rows;
        }

        private void LoadSeats(List<Ticket> list)
        {
            flpSeat.SuspendLayout();
            foreach (Control old in flpSeat.Controls.Cast<Control>().ToList())
            {
                flpSeat.Controls.Remove(old);
                old.Dispose();
            }

            var rows = BuildRows(list);
            int columns = rows.Count > 0 ? rows.Max(r => r.Value.Count) : 0;
            int labelWidth = 28;
            int gap = 6;
            int aisle = columns >= 6 ? 28 : 0;

            // Fit the map into the stage: 880px wide, and as tall as the space above the payment panel.
            int availableHeight = panel5.Top - flpSeat.Top - 12;
            int size = 40;
            if (columns > 0)
                size = Math.Min(size, (880 - 2 * (labelWidth + gap) - aisle) / columns - gap);
            if (rows.Count > 0)
                size = Math.Min(size, availableHeight / rows.Count - gap);
            size = Math.Max(size, 22);

            flpSeat.FlowDirection = FlowDirection.LeftToRight;
            flpSeat.WrapContents = true;
            flpSeat.AutoSize = false;

            int maxWidth = 0;
            foreach (var row in rows)
            {
                flpSeat.Controls.Add(CreateRowLabel(row.Key, labelWidth, size, gap));
                for (int i = 0; i < row.Value.Count; i++)
                {
                    Ticket ticket = row.Value[i];
                    SeatButton btnSeat = new SeatButton() { Width = size, Height = size };
                    btnSeat.Text = ticket.SeatName;
                    int leftGap = gap / 2 + ((aisle > 0 && i == row.Value.Count / 2) ? aisle : 0);
                    btnSeat.Margin = new Padding(leftGap, gap / 2, gap / 2, gap / 2);
                    if (ticket.Status == 1)
                        btnSeat.BackColor = Theme.SeatSold;
                    else
                        btnSeat.BackColor = Theme.SeatFree;
                    btnSeat.Click += BtnSeat_Click;
                    flpSeat.Controls.Add(btnSeat);

                    btnSeat.Tag = ticket;
                }
                Label right = CreateRowLabel(row.Key, labelWidth, size, gap);
                flpSeat.Controls.Add(right);
                flpSeat.SetFlowBreak(right, true);

                int rowWidth = 2 * (labelWidth + gap) + row.Value.Count * (size + gap) + aisle;
                maxWidth = Math.Max(maxWidth, rowWidth);
            }

            flpSeat.Size = new Size(maxWidth + 4, rows.Count * (size + gap) + 4);
            flpSeat.Left = panel1.Left + (panel1.Width - flpSeat.Width) / 2;
            flpSeat.ResumeLayout(true);
        }

        private static Label CreateRowLabel(string text, int width, int height, int gap)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Width = width,
                Height = height,
                Margin = new Padding(gap / 2, gap / 2, gap / 2, gap / 2),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = SeatPainter.Stage,
                Font = Theme.MakeFont(10f, FontStyle.Bold)
            };
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button btnSeat = sender as Button;
            if (btnSeat.BackColor == Theme.SeatFree)
            {
                grpLoaiVe.Enabled = true;
                rdoAdult.Checked = true;

                btnSeat.BackColor = Theme.SeatSelected;
                Ticket ticket = btnSeat.Tag as Ticket;

                ticket.Price = ticketPrice;
                displayPrice = ticket.Price;
                total += ticketPrice;
                payment = total - discount;
                ticket.Type = 1;

                listSeatSelected.Add(btnSeat);
                plusPoint++;
                lblPlusPoint.Text = plusPoint + "";
            }
            else if (btnSeat.BackColor == Theme.SeatSelected)
            {
                btnSeat.BackColor = Theme.SeatFree;
                Ticket ticket = btnSeat.Tag as Ticket;

                total -= ticket.Price;
                payment = total - discount;
                ticket.Price = 0;
                displayPrice = ticket.Price;
                ticket.Type = 0;

                listSeatSelected.Remove(btnSeat);
                plusPoint--;
                lblPlusPoint.Text = plusPoint + "";
                // Keep the ticket type group usable while other seats are still selected.
                if (listSeatSelected.Count == 0)
                    grpLoaiVe.Enabled = false;
            }
            else if (btnSeat.BackColor == Theme.SeatSold)
            {
                MessageBox.Show("Ghế số [" + btnSeat.Text + "] đã có người mua");
            }
            LoadBill();
            if (listSeatSelected.Count > 0)
            {
                chkCustomer.Enabled = true;
            }
            else
            {
                chkCustomer.Enabled = false;
            }
        }

        //dùng để ẩn hiện lable điểm tích lũy của khách hàng thành viên
        private void ShowOrHideLablePoint()
        {
            if (chkCustomer.Checked == true)
            {
                pnCustomer.Visible = true;
            }
            else
            {
                pnCustomer.Visible = false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn hủy tất cả những vé đã chọn ko?",
                "Hủy Mua Vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.No) return;
            foreach (Button btn in listSeatSelected)
            {
                btn.BackColor = Theme.SeatFree;
            }
            RestoreDefault();
            this.OnLoad(new EventArgs());
        }

        private void RestoreDefault()
        {
            listSeatSelected.Clear();

            rdoAdult.Checked = true;
            grpLoaiVe.Enabled = false;
            chkCustomer.Checked = false;
            chkCustomer.Enabled = false;

            ShowOrHideLablePoint();

            total = 0;
            displayPrice = 0;
            discount = 0;
            payment = 0;
            plusPoint = 0;

            LoadBill();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            if (listSeatSelected.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn vé trước khi thanh toán!");
                return;
            }
            string message = "Bạn có chắc chắn mua những vé: \n";
            foreach (Button btn in listSeatSelected)
            {
                message += "[" + btn.Text + "] ";
            }
            message += "\nKhông?";
            DialogResult result = MessageBox.Show(message, "Hỏi Mua",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                int ret = 0;
                if (chkCustomer.Checked == true)
                {
                    foreach (Button btn in listSeatSelected)
                    {
                        Ticket ticket = btn.Tag as Ticket;

                        ret += TicketBUS.BuyTicket(ticket.ID, ticket.Type, customer.ID, ticket.Price);
                    }
					customer.Point += plusPoint;
					CustomerBUS.UpdatePointCustomer(customer.ID, customer.Point);
                }
                else
                {
                    foreach (Button btn in listSeatSelected)
                    {
                        Ticket ticket = btn.Tag as Ticket;

                        ret += TicketBUS.BuyTicket(ticket.ID, ticket.Type, ticket.Price);
                    }
                }
                if (ret == listSeatSelected.Count)
                {
                    MessageBox.Show("Bạn đã mua vé thành công!");
                }
            }
            RestoreDefault();
            this.OnLoad(new EventArgs());
        }

        private void rdoStudent_Click(object sender, EventArgs e)
        {
            if (rdoStudent.Checked == true)
            {
                if (listSeatSelected.Count == 0) return;
                Ticket ticket = listSeatSelected[listSeatSelected.Count - 1].Tag as Ticket;
                ticket.Type = 2;

                float oldPrice = ticket.Price;
                ticket.Price = 0.8f * ticketPrice;
                displayPrice = ticket.Price;
                total = total + ticket.Price - oldPrice;
                payment = total - discount;

                LoadBill();
            }
        }

        private void rdoAdult_Click(object sender, EventArgs e)
        {
            if (rdoAdult.Checked == true)
            {
                if (listSeatSelected.Count == 0) return;
                Ticket ticket = listSeatSelected[listSeatSelected.Count - 1].Tag as Ticket;
                ticket.Type = 1;

                float oldPrice = ticket.Price;
                ticket.Price = ticketPrice;
                displayPrice = ticket.Price;
                total = total + ticket.Price - oldPrice;
                payment = total - discount;

                LoadBill();
            }
        }

        private void rdoChild_Click(object sender, EventArgs e)
        {
            if (rdoChild.Checked == true)
            {
                if (listSeatSelected.Count == 0) return;
                Ticket ticket = listSeatSelected[listSeatSelected.Count - 1].Tag as Ticket;
                ticket.Type = 3;

                float oldPrice = ticket.Price;
                ticket.Price = 0.7f * ticketPrice;
                displayPrice = ticket.Price;
                total = total + ticket.Price - oldPrice;
                payment = total - discount;

                LoadBill();
            }
        }

        private void chkCustomer_Click(object sender, EventArgs e)
        {
            if (chkCustomer.Checked == true)
            {
                frmCustomer frm = new frmCustomer();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    customer = frm.customer;
                    lblCustomerName.Text = customer.Name;
                    lblPoint.Text = customer.Point + "";
                    ShowOrHideLablePoint();
                }
                else
                {
                    chkCustomer.Checked = false;
                }
            }
            else
            {
                ShowOrHideLablePoint();
                customer = null;
            }
        }

        private void btnFreeTicket_Click(object sender, EventArgs e)
        {
            int freeTickets = (int)numericFreeTickets.Value;
            if (freeTickets <= 0) return;

            if (freeTickets > listSeat.Count)
            {
                MessageBox.Show("BẠN CHỈ ĐỔI ĐƯỢC TỐT ĐA [" + listSeatSelected.Count + "] VÉ", "THÔNG BÁO");
                return;
            }
            int pointFreeTicket = freeTickets * 5;
            if (customer.Point < pointFreeTicket)
            {
                MessageBox.Show("BẠN KHÔNG ĐỦ ĐIỂM TÍCH LŨY ĐỂ ĐỔI [" + freeTickets + "] VÉ", "THÔNG BÁO");
                return;
            }
            else
            {
                DialogResult result = MessageBox.Show("BẠN CÓ MUỐN DÙNG ĐIỂM TÍCH LŨY ĐỂ ĐỔI [" + freeTickets + "] VÉ MIỄN PHÍ KHÔNG?",
                                        "THÔNG BÁO", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    customer.Point -= pointFreeTicket;
                    plusPoint -= freeTickets;

                    if (CustomerBUS.UpdatePointCustomer(customer.ID, customer.Point))
                    {
                        MessageBox.Show("BẠN ĐÃ DỔI ĐƯỢC [" + freeTickets + "] VÉ MIỄN PHÍ THÀNH CÔNG", "THÔNG BÁO");
                    }
                    lblPoint.Text = "" + customer.Point;
                    lblPlusPoint.Text = "" + plusPoint;

                    for (int i = 0; i < listSeatSelected.Count && freeTickets > 0; i++)
                    {
                        Ticket ticket = listSeatSelected[i].Tag as Ticket;
                        if (ticket.Price != 0)
                        {
                            discount += ticket.Price;
                            ticket.Price = 0;
                            freeTickets--;
                        }
                    }

                    payment = total - discount;
                    LoadBill();
                }
            }
        }
    }
}
