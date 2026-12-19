using NUnit.Framework;
using Computer;
using Staff;
using Functions;

[Apartment(ApartmentState.STA)]
public class FormTests
{
    [Test]
    public void OpenForms()
    {
        using var db = new StaffStore(":memory:");
        using var staff = new StaffForm(db);
        using var pc = new ComputerForm(Catalog.Load(":memory:"));
        var model = new Cosine();
        using var table = new TableWindow(model);
        using var plot = new PlotWindow(model);
        foreach (Form form in new Form[] { staff, pc, table, plot })
        {
            form.Opacity = 0;
            form.ShowInTaskbar = false;
            form.Show();
        }
        model.Calculate(30);
        Assert.That(table.Controls.OfType<DataGridView>().Single().Rows.Count, Is.EqualTo(13));
        Assert.That(staff.Controls.OfType<DataGridView>().All(g => g.Rows.Count == 2), Is.True);
        Assert.That(pc.Controls.OfType<ComboBox>().Count(), Is.EqualTo(7));
        using var bitmap = new Bitmap(plot.Width, plot.Height);
        plot.DrawToBitmap(bitmap, plot.Bounds with { X = 0, Y = 0 });
        if (Environment.GetEnvironmentVariable("SAVE_FORMS") == "1")
        {
            foreach (Form form in new Form[] { staff, pc, table, plot })
            {
                using var image = new Bitmap(form.Width, form.Height);
                form.DrawToBitmap(image, new Rectangle(0, 0, form.Width, form.Height));
                image.Save(form.GetType().Name + ".png");
            }
        }
    }

    [Test]
    public void NegativeNumbers()
    {
        Assert.That(new ListStat(-7, -2, -8).Maximum(), Is.EqualTo(-2));
    }

    [Test]
    public void NotificationAndOrder()
    {
        using var db = new StaffStore(":memory:");
        var service = new Personnel(db);
        int notifications = 0;
        service.Changed += () => notifications++;
        service.Save(new Employee(0, 2, "Олег", "Мастер", 140000));
        Assert.That(service.Report(1)[0].Department, Is.EqualTo("Разработка"));
        service.Order = new ByTotal();
        Assert.That(service.Report(1)[0].Department, Is.EqualTo("Поддержка"));
        service.Delete(db.Employees().Single(e => e.DepartmentId == 2).Id);
        Assert.That(notifications, Is.EqualTo(2));
    }
}

