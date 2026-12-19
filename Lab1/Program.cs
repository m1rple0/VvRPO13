namespace Computer;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        var parts = Catalog.Load(Path.Combine(AppContext.BaseDirectory, "parts.db"));
        Application.Run(new ComputerForm(parts));
    }
}

public class ComputerForm : Form
{
    readonly List<ComboBox> choices = new();
    readonly Label result = new() { AutoSize = true };

    public ComputerForm(List<Part> parts)
    {
        Text = "Конфигурация ПК";
        Font = new Font("Segoe UI", 11);
        int y = 20;
        foreach (var group in parts.GroupBy(p => p.Category))
        {
            Controls.Add(new Label { Text = group.Key, Left = 20, Top = y, AutoSize = true });
            var box = new ComboBox { Left = 205, Top = y, Width = 390,
                DropDownStyle = ComboBoxStyle.DropDownList, DataSource = group.ToList() };
            Controls.Add(box);
            choices.Add(box);
            y += 48;
        }
        result.Location = new Point(20, y);
        Controls.Add(result);
        ClientSize = new Size(620, y + 60);
        foreach (var box in choices)
            box.SelectedIndexChanged += (s, e) => Calculate();
        Shown += (s, e) => Calculate();
    }

    void Calculate()
    {
        var selected = choices.Select(box => box.SelectedItem).OfType<Part>().ToList();
        if (selected.Count != choices.Count) return;
        try
        {
            result.Text = $"Стоимость сборки: {Configuration.Total(selected):N0} руб.";
        }
        catch (ArgumentException error)
        {
            result.Text = error.Message;
        }
    }
}
