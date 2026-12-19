using System.Data.SQLite;

namespace Computer;

public record Part(string Category, string Name, int Price, string Socket)
{
    public override string ToString() => $"{Name}    {Price:N0} руб.";
}

public static class Catalog
{
    public static List<Part> Load(string file)
    {
        using var db = new SQLiteConnection(new SQLiteConnectionStringBuilder { DataSource = file }.ToString());
        db.Open();
        using var command = db.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Part(Category TEXT, Name TEXT PRIMARY KEY, Price INTEGER, Socket TEXT);
            INSERT OR IGNORE INTO Part VALUES
            ('Процессор','Ryzen 5 5600',9500,'AM4'),('Процессор','Core i5-12400F',11500,'LGA1700'),
            ('Плата','B550 DDR4',8500,'AM4'),('Плата','B660 DDR4',10500,'LGA1700'),
            ('Память','DDR4 16 ГБ',4000,''),('Память','DDR4 32 ГБ',7500,''),
            ('Видеокарта','RX 6600',21000,''),('Видеокарта','RTX 4060',32000,''),
            ('Накопитель','SSD 512 ГБ',3500,''),('Накопитель','SSD 1 ТБ',6000,''),
            ('Блок питания','600 Вт',4500,''),('Блок питания','750 Вт',6200,''),
            ('Корпус','ATX Basic',3000,''),('Корпус','ATX Air',5200,'');
            SELECT Category,Name,Price,Socket FROM Part ORDER BY rowid;
            """;
        using var rows = command.ExecuteReader();
        var parts = new List<Part>();
        while (rows.Read())
            parts.Add(new Part(rows.GetString(0), rows.GetString(1), rows.GetInt32(2), rows.GetString(3)));
        return parts;
    }
}

public static class Configuration
{
    public static int Total(List<Part> parts)
    {
        var sockets = parts.Where(p => p.Socket != "").Select(p => p.Socket);
        if (sockets.Distinct().Count() > 1)
            throw new ArgumentException("Сокеты процессора и платы не совпадают.");
        return parts.Sum(p => p.Price);
    }
}
