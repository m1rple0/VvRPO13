using NUnit.Framework;
using Computer;
using Functions;
using Staff;

public class Checks
{
    [Test]
    public void PartsAndSockets()
    {
        var parts = Catalog.Load(":memory:");
        var build = parts.GroupBy(x => x.Category).Select(g => g.First()).ToList();
        Assert.That(Configuration.Total(build), Is.EqualTo(54000));
        build[0] = parts[1];
        Assert.Throws<ArgumentException>(() => Configuration.Total(build));
    }

    [Test]
    public void TwoSubscribers()
    {
        var model = new Cosine();
        List<Sample> table = null, plot = null;
        model.Changed += data => table = data;
        model.Changed += data => plot = data;
        model.Calculate(30);
        Assert.That(table, Is.SameAs(plot));
        Assert.That(table.Count, Is.EqualTo(13));
        Assert.That(plot[6].Value, Is.EqualTo(-1));
        model.Calculate(7);
        Assert.That(table.Last().Angle, Is.EqualTo(360));
        Assert.That(plot.Count, Is.EqualTo(53));
    }

    [Test]
    public void DepartmentTotals()
    {
        using var db = new StaffStore(":memory:");
        var service = new Personnel(db);
        var rows = service.Report(1);
        Assert.That(rows.Count, Is.EqualTo(2));
        Assert.That(rows[0], Is.EqualTo(new Summary("Разработка", 2, 130000, 65000)));
        Assert.That(rows[1].Count, Is.Zero);
        Assert.That(rows[1].Average, Is.Zero);
        Assert.That(service.Report(2)[0].Total, Is.EqualTo(50000));
    }

    [Test]
    public void ChangesSurviveRestart()
    {
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".db");
        try
        {
            using (var db = new StaffStore(path))
                new Personnel(db).Save(new Employee(0, 2, " Сергей ", "Инженер", 42000));
            using var reopened = new StaffStore(path);
            var service = new Personnel(reopened);
            var person = reopened.Employees().Single(p => p.Name == "Сергей");
            service.Save(person with { Salary = 48000 });
            Assert.That(service.Report(1)[1].Total, Is.EqualTo(48000));
            reopened.Delete(person.Id);
            Assert.That(service.Report(1)[1].Count, Is.Zero);
        }
        finally { File.Delete(path); }
    }

    [TestCase("", 100)]
    [TestCase("Иван", 0)]
    [TestCase("Иван", -1)]
    public void InvalidCard(string name, int salary)
    {
        using var db = new StaffStore(":memory:");
        var service = new Personnel(db);
        Assert.Throws<ArgumentException>(() => service.Save(new Employee(0, 1, name, "Инженер", salary)));
        Assert.That(db.Employees().Count, Is.EqualTo(3));
    }

    [Test]
    public void EmployeeReport()
    {
        var man = new Employees.Employee { Gender = "М", BirthDate = new DateTime(1950, 1, 1) };
        var woman = new Employees.Employee { Gender = "Ж", BirthDate = new DateTime(2000, 1, 1) };
        var report = new Employees.StatisticsService().Calculate(new() { man, woman }, new DateTime(2026, 1, 1));
        Assert.That(report.Total, Is.EqualTo(2));
        Assert.That(report.MenPensioners, Is.EqualTo(1));
        Assert.That(report.WomenPensioners, Is.Zero);
    }

    [Test]
    public void Statistics()
    {
        var list = new ListStat(9, 4, 1, 2);
        Assert.That(list.Maximum(), Is.EqualTo(9));
        Assert.That(list.Median(), Is.EqualTo(3));
        Assert.That(new ListStat(3, 5, 1).Median(), Is.EqualTo(3));
        Assert.That(list.Average(true, false), Is.EqualTo(5));
        Assert.That(list.Average(false, true), Is.EqualTo(7.0 / 3));
        Assert.That(list.Average(true, true), Is.EqualTo(3));
        Assert.Throws<InvalidOperationException>(() => new ListStat().Median());
    }
}
