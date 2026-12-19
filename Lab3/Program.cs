namespace Functions;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var model = new Cosine();
        using var table = new TableWindow(model);
        using var plot = new PlotWindow(model);
        table.Shown += (s, e) =>
        {
            plot.Show(table);
            model.Calculate(30);
        };
        Application.Run(table);
    }
}

public record Sample(int Angle, double Value);

public class Cosine
{
    public event Action<List<Sample>> Changed;

    public void Calculate(int step)
    {
        if (step <= 0) throw new ArgumentOutOfRangeException(nameof(step));
        var points = new List<Sample>();
        for (int angle = 0; angle < 360; angle += step)
            points.Add(new Sample(angle, Math.Cos(angle * Math.PI / 180)));
        points.Add(new Sample(360, 1));
        Changed?.Invoke(points);
    }
}

public class TableWindow : Form
{
    public TableWindow(Cosine model)
    {
        Text = "Таблица косинусов";
        StartPosition = FormStartPosition.Manual;
        Location = new Point(25, 70);
        ClientSize = new Size(360, 470);
        var step = new NumericUpDown { Minimum = 1, Maximum = 90, Value = 30, Left = 160, Top = 12 };
        Controls.Add(new Label { Text = "Шаг в градусах", Left = 12, Top = 14, Width = 145 });
        Controls.Add(step);
        var grid = new DataGridView { Dock = DockStyle.Bottom, Height = 410, ReadOnly = true,
            RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
        Controls.Add(grid);
        model.Changed += points =>
        {
            grid.DataSource = points;
            grid.Columns[0].HeaderText = "Угол, °";
            grid.Columns[1].HeaderText = "Косинус";
            grid.Columns[1].DefaultCellStyle.Format = "F4";
        };
        step.ValueChanged += (s, e) => model.Calculate((int)step.Value);
    }
}

public class PlotWindow : Form
{
    List<Sample> samples = new();

    public PlotWindow(Cosine model)
    {
        Text = "График косинуса";
        StartPosition = FormStartPosition.Manual;
        Location = new Point(410, 70);
        ClientSize = new Size(570, 400);
        MinimumSize = new Size(320, 220);
        ControlBox = false;
        BackColor = Color.White;
        DoubleBuffered = ResizeRedraw = true;
        model.Changed += points =>
        {
            samples = points;
            Invalidate();
        };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int width = ClientSize.Width - 90;
        int middle = ClientSize.Height / 2;
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        for (int i = -1; i <= 1; i++)
        {
            int y = middle - i * (middle - 40);
            g.DrawLine(Pens.LightGray, 45, y, 45 + width, y);
            g.DrawString(i.ToString(), Font, Brushes.Black, 10, y - 10);
        }
        for (int x = 0; x <= 360; x += 90)
            g.DrawString(x + "°", Font, Brushes.Black, 35 + x * width / 360, 2 * middle - 30);
        using var pen = new Pen(Color.Teal, 3);
        var points = samples.Select(p => new PointF(45 + p.Angle * width / 360f,
            middle - (float)p.Value * (middle - 40))).ToArray();
        if (points.Length > 1) g.DrawLines(pen, points);
        foreach (var point in points)
            g.FillEllipse(Brushes.Teal, point.X - 3, point.Y - 3, 6, 6);
    }
}
