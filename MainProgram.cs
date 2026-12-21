class MainProgram
{
    public static void Main(string[] args)
    {
        Console.CursorVisible = false;

        Board board = new Board(20, 10);
        board.Draw();

        Snake snake = new Snake(new Point(5, 5), board);
        snake.Draw();

        Food food = new Food();
        do { food.Spawn(board); } while (snake.IsAt(food.position));
        food.Draw();

        int bestScore = HighScoreStorage.Load();
        int score = 0;
        Console.SetCursorPosition(0, board.height + 1);
        Console.Write($"Score: {score}");

        while (true)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKey key = Console.ReadKey(true).Key;
                if (key == ConsoleKey.W)
                {
                    snake.ChangeDirection(Direction.Up);
                }
                else if (key == ConsoleKey.S)
                {
                    snake.ChangeDirection(Direction.Down);
                }
                else if (key == ConsoleKey.A)
                {
                    snake.ChangeDirection(Direction.Left);
                }
                else if (key == ConsoleKey.D)
                {
                    snake.ChangeDirection(Direction.Right);
                }

            }
            if (!snake.Move()) break;
            if (snake.Head == food.position)
            {
                score += 10;
                Console.SetCursorPosition(0, board.height + 1);
                Console.Write($"Score: {score}");
                snake.Grow();
                do { food.Spawn(board); } while (snake.IsAt(food.position));

                food.Draw();
            }
            snake.Draw();
            Thread.Sleep(300);
        }

        HighScoreStorage.SaveIfHigher(score);
        bestScore = HighScoreStorage.Load();
        Console.SetCursorPosition(0, board.height + 1);
        Console.WriteLine($"Score: {score} | Best: {bestScore}");

    }
}

public readonly record struct Point(int x, int y);

class Board
{
    char border = '#';
    public int width { get; set; }
    public int height {  get; set; }

    public Board(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public void Draw()
    {
        for (int x = 0; x < width; x++)
        {
            Console.SetCursorPosition(x, 0);
            Console.Write(border);
            Console.SetCursorPosition(x, height - 1);
            Console.Write(border);
        }
        for (int y = 0; y < height; y++)
        {
            Console.SetCursorPosition(0, y);
            Console.Write(border);
            Console.SetCursorPosition(width - 1, y);
            Console.Write(border);
        }
    }
}

enum Direction
{
    Left, Right, Up, Down
}

class Snake
{
    char bodySym = ' ';
    char headSym = ' ';
    private List<Point> _body;
    private Direction _currentDirection;
    private Board _board;
    public Point Head => _body[0];

    public Snake(Point startPos, Board board)
    {
        _body = new List<Point> { };
        _currentDirection = Direction.Right;
        _board = board;
        for (int i = 0; i < 5; i++)
        {
            _body.Add(new Point(startPos.x - i, startPos.y));
        }
    }

    public void Draw()
    {
        Console.BackgroundColor = ConsoleColor.Green;
        Console.SetCursorPosition(Head.x, Head.y);
        Console.Write(headSym);
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        foreach (var point in _body.Skip(1))
        {
            Console.SetCursorPosition(point.x, point.y);
            Console.Write(bodySym);
        }
        Console.ResetColor();
    }

    public Point NextHeadPos()
    {
        return _currentDirection switch
        {
            Direction.Up => new Point(Head.x, Head.y - 1),
            Direction.Down => new Point(Head.x, Head.y + 1),
            Direction.Left => new Point(Head.x - 1, Head.y),
            Direction.Right => new Point(Head.x + 1, Head.y),
            _ => Head
        };
    }

    public bool Move()
    {
        Point nextHead = NextHeadPos();
        _body.Insert(0, nextHead);

        Point tail = _body.Last();
        Console.SetCursorPosition(tail.x, tail.y);
        Console.Write(' ');
        _body.RemoveAt(_body.Count - 1);

        if ((Head.x >= _board.width - 1 || Head.x <= 0 || Head.y >= _board.height - 1 || Head.y <= 0) ||
            _body.Skip(1).Contains(Head))
        {
            return false;
        }

        return true;
    }

    public void ChangeDirection(Direction new_direction)
    {
        if (!((new_direction == Direction.Up && _currentDirection == Direction.Down) || 
            (new_direction == Direction.Down && _currentDirection == Direction.Up) ||
            (new_direction == Direction.Left && _currentDirection == Direction.Right) ||
            (new_direction == Direction.Right && _currentDirection == Direction.Left)))
        {
            _currentDirection = new_direction;
        }
    }

    public void Grow()
    {
        Point tail = _body.Last();
        _body.Add(new Point(tail.x - 1, tail.y));
    }

    public bool IsAt(Point position)
    {
        return _body.Contains(position);
    }
}

class Food
{
    char food = '$';
    private Random _random = new Random();
    public Point position { get; set; }

    public void Spawn(Board board)
    {
        position = new Point(_random.Next(1, board.width - 1), _random.Next(1, board.height - 1));        
    }
    public void Draw()
    {
        Console.SetCursorPosition(position.x, position.y);
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write(food);
        Console.ResetColor();
    }
}