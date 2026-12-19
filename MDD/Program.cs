namespace Dice;

public class Player
{
    public string Name { get; }
    public int Games { get; private set; }
    public int Wins { get; private set; }
    public int Draws { get; private set; }

    public Player(string name) { Name = name; }

    public void Record(int score, int other)
    {
        Games++;
        if (score > other) Wins++;
        if (score == other) Draws++;
    }
}

public class Game
{
    public List<Player> Players { get; } = new();

    public void Add(string name)
    {
        name = name.Trim();
        if (name == "" || Players.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Введите новое непустое имя.");
        Players.Add(new Player(name));
    }

    public string Play(Player first, Player second)
    {
        if (first == second) throw new ArgumentException("Нужны два разных игрока.");
        int a = Random.Shared.Next(1, 7);
        int b = Random.Shared.Next(1, 7);
        first.Record(a, b);
        second.Record(b, a);
        string winner = a == b ? "Ничья" : "Победитель — " + (a > b ? first.Name : second.Name);
        return $"{first.Name} {a} : {b} {second.Name}. {winner}";
    }
}

static class Program
{
    static void Main()
    {
        var game = new Game();
        while (true)
        {
            Console.WriteLine("1 — добавить игрока, 2 — бросить кости, 3 — статистика, 0 — выход");
            string choice = Console.ReadLine();
            if (choice == null || choice == "0") return;
            try
            {
                if (choice == "1")
                {
                    Console.Write("Имя: ");
                    game.Add(Console.ReadLine() ?? "");
                }
                if (choice == "2" || choice == "3")
                {
                    int number = 1;
                    foreach (var p in game.Players)
                        Console.WriteLine($"{number++}. {p.Name}: игр {p.Games}, побед {p.Wins}, ничьих {p.Draws}");
                }
                if (choice == "2")
                {
                    Console.WriteLine("Введите номера двух игроков, каждый с новой строки.");
                    if (int.TryParse(Console.ReadLine(), out int a) && int.TryParse(Console.ReadLine(), out int b))
                        {
                        if (a < 1 || b < 1 || a > game.Players.Count || b > game.Players.Count)
                            throw new ArgumentException("Номер игрока не найден.");
                        Console.WriteLine(game.Play(game.Players[a - 1], game.Players[b - 1]));
                    }
                }
            }
            catch (ArgumentException error) { Console.WriteLine(error.Message); }
        }
    }
}
