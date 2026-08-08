using System;
using System.Drawing;
using System.Management;
using System.Runtime.InteropServices; // Required for DllImport
using System.Windows.Forms;

public class DimClockForm : Form
{
    // --- Win32 Power Management API ---
    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern uint SetThreadExecutionState(uint esFlags);

    private const uint ES_CONTINUOUS = 0x80000000;
    private const uint ES_DISPLAY_REQUIRED = 0x00000002;
    private const uint ES_SYSTEM_REQUIRED = 0x00000001;

    private Timer timer;
    private Color background = Color.FromArgb(0, 0, 0);
    private Color darkGrayDim = Color.FromArgb(40, 40, 40);
    private Color silverDim = Color.FromArgb(60, 60, 60);

    private byte originalBrightness = 50;

    public DimClockForm()
    {
        // Prevent display turn-off & sleep while app is active
        SetThreadExecutionState(ES_CONTINUOUS | ES_DISPLAY_REQUIRED | ES_SYSTEM_REQUIRED);

        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.TopMost = true;
        this.BackColor = background;
        this.Bounds = Screen.PrimaryScreen.Bounds;
        this.DoubleBuffered = true;
        this.ShowInTaskbar = false;

// Loads the embedded /win32icon into the Window and Taskbar automatically
try {
    this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
} catch { }

        Cursor.Hide();

        originalBrightness = GetCurrentBrightness();
        SetBrightness(0);

        this.KeyDown += (s, e) => CloseApp();
        this.MouseDown += (s, e) => CloseApp();

        this.Paint += new PaintEventHandler(OnPaint);

        timer = new Timer();
        timer.Interval = 1000;
        timer.Tick += (s, e) => {
            this.Invalidate();
        };
        timer.Start();
    }

    private byte GetCurrentBrightness()
    {
        try
        {
            using (var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT CurrentBrightness FROM WmiMonitorBrightness"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    return (byte)obj["CurrentBrightness"];
                }
            }
        }
        catch { }
        return 50;
    }

    private void SetBrightness(byte targetBrightness)
    {
        try
        {
            using (var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM WmiMonitorBrightnessMethods"))
            {
                foreach (ManagementObject obj in searcher.Get())
                {
                    obj.InvokeMethod("WmiSetBrightness", new object[] { 1, targetBrightness });
                }
            }
        }
        catch { }
    }

    private void OnPaint(object sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        int width = this.Width;
        int height = this.Height;
        Point center = new Point(width / 2, height / 2);

        int radius = (Math.Min(width, height) / 2) * 8 / 10;
        DateTime now = DateTime.Now;

        using (Pen rimPen = new Pen(darkGrayDim, 2))
        {
            g.DrawEllipse(rimPen, center.X - radius, center.Y - radius, radius * 2, radius * 2);
        }

        for (int i = 0; i < 60; i++)
        {
            double angle = i * 6 * Math.PI / 180.0;
            int markerRadius = radius - 10;
            Point markerPoint = new Point(
                (int)(center.X + markerRadius * Math.Sin(angle)),
                (int)(center.Y - markerRadius * Math.Cos(angle))
            );

            int dotSize = (i % 5 == 0) ? 6 : 2;
            using (SolidBrush dotBrush = new SolidBrush(darkGrayDim))
            {
                g.FillEllipse(dotBrush, markerPoint.X - dotSize / 2, markerPoint.Y - dotSize / 2, dotSize, dotSize);
            }
        }

        double secAngle = (now.Second * 6) * Math.PI / 180.0;
        double minAngle = (now.Minute * 6 + now.Second / 10.0) * Math.PI / 180.0;
        double hourAngle = (now.Hour % 12 * 30 + now.Minute / 2.0) * Math.PI / 180.0;

        DrawHand(g, center, hourAngle, radius * 0.5, 8, silverDim);
        DrawHand(g, center, minAngle, radius * 0.8, 5, silverDim);
        DrawHand(g, center, secAngle, radius * 0.9, 2, silverDim);

        using (SolidBrush hubBrush = new SolidBrush(darkGrayDim))
        {
            g.FillEllipse(hubBrush, center.X - 10, center.Y - 10, 20, 20);
        }
    }

    private void DrawHand(Graphics g, Point center, double angle, double length, float width, Color color)
    {
        using (Pen pen = new Pen(color, width))
        {
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            Point endPoint = new Point(
                (int)(center.X + length * Math.Sin(angle)),
                (int)(center.Y - length * Math.Cos(angle))
            );
            g.DrawLine(pen, center.X, center.Y, endPoint.X, endPoint.Y);
        }
    }

    private void CloseApp()
    {
        timer.Stop();
        timer.Dispose();

        SetBrightness(originalBrightness);

        // Restore normal Windows power/screen-off behavior upon exit
        SetThreadExecutionState(ES_CONTINUOUS);

        Cursor.Show();
        Application.Exit();
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new DimClockForm());
    }
}