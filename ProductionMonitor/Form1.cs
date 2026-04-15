using PM.Core;
using PM.Models;
using System.Collections.Concurrent;

namespace ProductionMonitor
{
    public partial class Form1 : Form
    {
        private readonly System.Windows.Forms.Timer _timer = new();
        private readonly System.Windows.Forms.Timer _batchTimer = new();
        private readonly DeviceService _service = new();
        private readonly ConcurrentQueue<List<TagValue>>
            _pendingUpdates = new();
        private readonly Dictionary<string, string>
            _lastValues = new();
        private DateTime _lastUiUpdate = DateTime.MinValue;
        private readonly TimeSpan _throttle =
            TimeSpan.FromMilliseconds(200);
        private volatile bool _isClosing;

        private readonly Color clrBg =
            Color.FromArgb(28, 35, 45);
        private readonly Color clrCard =
            Color.FromArgb(38, 48, 60);
        private readonly Color clrHeader =
            Color.FromArgb(22, 28, 36);
        private readonly Color clrOrange =
            Color.FromArgb(255, 140, 0);
        private readonly Color clrGreen =
            Color.FromArgb(0, 200, 100);
        private readonly Color clrRed =
            Color.FromArgb(220, 50, 50);
        private readonly Color clrText = Color.White;
        private readonly Color clrSubText =
            Color.FromArgb(160, 175, 190);
        private readonly Color clrBorder =
            Color.FromArgb(55, 70, 85);

        public Form1()
        {
            InitializeComponent();
            InitColors();
            InitTimers();
            InitService();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (_isClosing) return;
            _isClosing = true;
            _timer.Stop();
            _batchTimer.Stop();
            _service.Dispose();
            Thread.Sleep(200);
        }

        private void InitService()
        {
            _service.OnDeviceStatusChanged += (id, online) =>
            {
                if (_isClosing) return;
                UpdateDeviceCard(id, online);
            };

            _service.OnDevicesRefreshed += devices =>
            {
                if (_isClosing) return;
                LoadDeviceCards(devices);
            };

            _service.OnError += msg =>
            {
                if (_isClosing) return;
                MessageBox.Show(msg);
            };

            _service.OnLog += msg =>
                System.Diagnostics.Debug.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss}] {msg}");

            var devices = _service.Initialize();
            LoadDeviceCards(devices);
        }

        private void LoadDeviceCards(List<PlcDevice> devices)
        {
            if (_isClosing) return;
            flowDevices.Controls.Clear();
            foreach (var d in devices)
                flowDevices.Controls.Add(
                    CreateDeviceCard(d.Id, d.Name, d.IsOnline));
            UpdateStatusBar(
                devices.Count(d => d.IsOnline),
                devices.Count(d => !d.IsOnline),
                devices.Count);
        }

        private void UpdateStatusBar(
            int online, int offline, int total)
        {
            lblOnline.Text = $"▶ 运行: {online}";
            lblOffline.Text = $"■ 停机: {offline}";
            lblTotal.Text = $"总计: {total}";
        }

        private async void OnDeviceCardClick(
            int deviceId, string deviceName)
        {
            if (_isClosing) return;

            lblDetailTitle.Text =
                $"设备详细参数  |  当前查看：{deviceName}";

            dgvTags.SuspendLayout();
            dgvTags.Rows.Clear();
            foreach (var tag in _service.GetTags(deviceId))
                dgvTags.Rows.Add(tag.TagName,
                    tag.Description, "-", tag.Unit, "等待");
            dgvTags.ResumeLayout();

            _lastValues.Clear();
            while (_pendingUpdates.TryDequeue(out _)) { }

            await _service.ConnectDeviceAsync(
                deviceId,
                online =>
                {
                    if (_isClosing) return;
                    lblDetailTitle.Text = online
                        ? $"设备详细参数  |  {deviceName} 🟢 已连接"
                        : $"设备详细参数  |  {deviceName} 🔴 断开";
                },
                values =>
                {
                    if (_isClosing) return;
                    if (deviceId != _service.CurrentDeviceId)
                        return;
                    _pendingUpdates.Enqueue(values);
                });
        }

        private void FlushPendingUpdates()
        {
            if (_isClosing || _pendingUpdates.IsEmpty) return;

            List<TagValue>? latest = null;
            while (_pendingUpdates.TryDequeue(out var u))
                latest = u;
            if (latest == null) return;

            var now = DateTime.Now;
            if (now - _lastUiUpdate < _throttle) return;
            _lastUiUpdate = now;

            var map = latest.ToDictionary(v => v.TagName);

            dgvTags.SuspendLayout();
            try
            {
                for (int i = 0; i < dgvTags.Rows.Count; i++)
                {
                    var name = dgvTags.Rows[i]
                        .Cells["colTagName"].Value?.ToString();
                    if (name == null ||
                        !map.TryGetValue(name, out var m))
                        continue;

                    var val = m.Value.ToString("F2");
                    if (_lastValues.TryGetValue(name, out var last)
                        && last == val) continue;

                    _lastValues[name] = val;
                    dgvTags.Rows[i].Cells["colValue"].Value = val;
                    dgvTags.Rows[i].Cells["colStatus"].Value =
                        m.IsAlarm ? "⚠ 报警" : "正常";
                    dgvTags.Rows[i].DefaultCellStyle.ForeColor =
                        m.IsAlarm ? clrRed : clrText;
                }
            }
            finally { dgvTags.ResumeLayout(); }
        }

        private void UpdateDeviceCard(int deviceId, bool isOnline)
        {
            if (_isClosing) return;
            foreach (Control c in flowDevices.Controls)
            {
                if (c is not Panel card) continue;
                if (!card.Controls.OfType<Label>()
                    .Any(l => l.Text == $"#{deviceId:D2}"))
                    continue;

                card.BackColor = isOnline
                    ? Color.FromArgb(30, 50, 40)
                    : Color.FromArgb(50, 30, 30);

                foreach (Control ch in card.Controls)
                {
                    if (ch is Panel bar &&
                        bar.Dock == DockStyle.Top)
                        bar.BackColor = isOnline
                            ? clrGreen : clrRed;

                    if (ch is Label lbl &&
                        (lbl.Text.Contains("运行") ||
                         lbl.Text.Contains("停机")))
                    {
                        lbl.Text = isOnline
                            ? "▶ 运行" : "■ 停机";
                        lbl.ForeColor = isOnline
                            ? clrGreen : clrRed;
                    }
                }
            }

            int on = flowDevices.Controls.OfType<Panel>()
                .Count(p => p.BackColor ==
                    Color.FromArgb(30, 50, 40));
            UpdateStatusBar(on,
                flowDevices.Controls.Count - on,
                flowDevices.Controls.Count);
        }

        private Panel CreateDeviceCard(
            int id, string name, bool isOnline)
        {
            var card = new Panel
            {
                Width = 115,
                Height = 80,
                BackColor = isOnline
                    ? Color.FromArgb(30, 50, 40)
                    : Color.FromArgb(50, 30, 30),
                Margin = new Padding(4),
                Cursor = Cursors.Hand
            };
            card.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 3,
                BackColor = isOnline ? clrGreen : clrRed
            });
            card.Controls.Add(new Label
            {
                Text = $"#{id:D2}",
                ForeColor = clrOrange,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                Location = new Point(8, 10),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = name,
                ForeColor = clrSubText,
                Font = new Font("微软雅黑", 8),
                Location = new Point(8, 32),
                AutoSize = true
            });
            card.Controls.Add(new Label
            {
                Text = isOnline ? "▶ 运行" : "■ 停机",
                ForeColor = isOnline ? clrGreen : clrRed,
                Font = new Font("微软雅黑", 9, FontStyle.Bold),
                Location = new Point(8, 54),
                AutoSize = true
            });

            int cId = id; string cName = name;
            card.Click += (s, e) =>
                OnDeviceCardClick(cId, cName);
            foreach (Control c in card.Controls)
                c.Click += (s, e) =>
                    OnDeviceCardClick(cId, cName);
            return card;
        }

        private void InitColors()
        {
            pnlTop.Controls.Add(new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 3,
                BackColor = clrOrange
            });
            pnlBottom.Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = clrBorder
            });
            flowDevices.BackColor = clrBg;
            dgvTags.BackgroundColor = clrCard;
            dgvTags.ForeColor = clrText;
            dgvTags.GridColor = clrBorder;
            dgvTags.EnableHeadersVisualStyles = false;
            dgvTags.RowHeadersVisible = false;
            dgvTags.Font = new Font("微软雅黑", 10);
            dgvTags.RowTemplate.Height = 38;
            dgvTags.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTags.ColumnHeadersDefaultCellStyle.BackColor =
                clrHeader;
            dgvTags.ColumnHeadersDefaultCellStyle.ForeColor =
                clrOrange;
            dgvTags.ColumnHeadersDefaultCellStyle.Font =
                new Font("微软雅黑", 9, FontStyle.Bold);
            dgvTags.ColumnHeadersHeight = 36;
            dgvTags.DefaultCellStyle.BackColor = clrCard;
            dgvTags.DefaultCellStyle.ForeColor = clrText;
            dgvTags.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(55, 70, 90);
            dgvTags.DefaultCellStyle.SelectionForeColor = clrText;
            dgvTags.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            dgvTags.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(44, 55, 68);
        }

        private void InitTimers()
        {
            _timer.Interval = 1000;
            _timer.Tick += (s, e) =>
            {
                if (_isClosing) return;
                lblTime.Text = DateTime.Now
                    .ToString("yyyy-MM-dd HH:mm:ss");
                lblTitle.Left =
                    (pnlTop.Width - lblTitle.Width) / 2;
                lblTitle.Top = 16;
                lblTime.Left =
                    pnlTop.Width - lblTime.Width - 24;
                lblTime.Top = 18;
            };
            _timer.Start();

            _batchTimer.Interval = 200;
            _batchTimer.Tick += (s, e) => FlushPendingUpdates();
            _batchTimer.Start();
        }
    }
}
