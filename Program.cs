using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace cotuong
{
    // ==========================================
    // 1. CLASS QUÂN CỜ (PIECE)
    // ==========================================
    class Piece
    {
        public char Name { get; }    // K, A, B, N, R, C, P
        public char Color { get; }   // 'R' (Đỏ), 'B' (Đen)

        public Piece(char name, char color)
        {
            Name = name;
            Color = color;
        }

        public override string ToString()
        {
            // Đỏ in HOA, Đen in thường để phân biệt trên màn hình console
            return Color == 'R' ? $"R{Name}" : $"B{char.ToLower(Name)}";
        }
    }

    // ==========================================
    // 2. CLASS BÀN CỜ (BOARD) & THUẬT TOÁN BẮT LỖI
    // ==========================================
    class Board
    {
        public Piece[,] Grid { get; private set; }

        public Board()
        {
            Grid = new Piece[10, 9];
            SetupBoard();
        }

        private void SetupBoard()
        {
            // --- Thiết lập quân ĐEN (B) ở phía trên (Dòng 0 - 3) ---
            Grid[0, 0] = new Piece('R', 'B'); Grid[0, 8] = new Piece('R', 'B'); // Xe
            Grid[0, 1] = new Piece('N', 'B'); Grid[0, 7] = new Piece('N', 'B'); // Mã
            Grid[0, 2] = new Piece('B', 'B'); Grid[0, 6] = new Piece('B', 'B'); // Tượng
            Grid[0, 3] = new Piece('A', 'B'); Grid[0, 5] = new Piece('A', 'B'); // Sĩ
            Grid[0, 4] = new Piece('K', 'B');                                   // Tướng
            Grid[2, 1] = new Piece('C', 'B'); Grid[2, 7] = new Piece('C', 'B'); // Pháo
            for (int j = 0; j < 9; j += 2) Grid[3, j] = new Piece('P', 'B');    // Tốt

            // --- Thiết lập quân ĐỎ (R) ở phía dưới (Dòng 6 - 9) ---
            Grid[9, 0] = new Piece('R', 'R'); Grid[9, 8] = new Piece('R', 'R');
            Grid[9, 1] = new Piece('N', 'R'); Grid[9, 7] = new Piece('N', 'R');
            Grid[9, 2] = new Piece('B', 'R'); Grid[9, 6] = new Piece('B', 'R');
            Grid[9, 3] = new Piece('A', 'R'); Grid[9, 5] = new Piece('A', 'R');
            Grid[9, 4] = new Piece('K', 'R');
            Grid[7, 1] = new Piece('C', 'R'); Grid[7, 7] = new Piece('C', 'R');
            for (int j = 0; j < 9; j += 2) Grid[6, j] = new Piece('P', 'R');
        }

        public void Display()
        {
            Console.Clear();
            Console.WriteLine("\n      0    1    2    3    4    5    6    7    8");
            Console.WriteLine("   +----+----+----+----+----+----+----+----+----+");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($" {i} |");
                for (int j = 0; j < 9; j++)
                {
                    Piece piece = Grid[i, j];
                    if (piece != null)
                    {
                        Console.ForegroundColor = piece.Color == 'R' ? ConsoleColor.Red : ConsoleColor.Cyan;
                        Console.Write($" {piece} ");
                        Console.ResetColor();
                        Console.Write("|");
                    }
                    else
                    {
                        Console.Write(" -- |");
                    }
                }
                Console.WriteLine();
                if (i == 4)
                    Console.WriteLine("   +====[ S Ô N G ]==[ SỞ  HÀ  HÁN  GIỚI ]======+");
                else if (i < 9)
                    Console.WriteLine("   +----+----+----+----+----+----+----+----+----+");
            }
            Console.WriteLine("   +----+----+----+----+----+----+----+----+----+");
        }

        public (bool isValid, string errorMsg) IsValidMove(int si, int sj, int ei, int ej)
        {
            if (si < 0 || si >= 10 || sj < 0 || sj >= 9 || ei < 0 || ei >= 10 || ej < 0 || ej >= 9)
                return (false, "Tọa độ vượt giới hạn bàn cờ!");

            Piece piece = Grid[si, sj];
            if (piece == null)
                return (false, "Vị trí bắt đầu không có quân cờ!");

            Piece target = Grid[ei, ej];
            if (target != null && target.Color == piece.Color)
                return (false, "Không thể ăn quân của phe mình!");

            int di = ei - si;
            int dj = ej - sj;

            switch (piece.Name)
            {
                case 'K': // TƯỚNG
                    if (piece.Color == 'R' && (ei < 7 || ei > 9 || ej < 3 || ej > 5))
                        return (false, "Tướng Đỏ phải ở trong Cung (Dòng 7-9, Cột 3-5)!");
                    if (piece.Color == 'B' && (ei < 0 || ei > 2 || ej < 3 || ej > 5))
                        return (false, "Tướng Đen phải ở trong Cung (Dòng 0-2, Cột 3-5)!");
                    if (Math.Abs(di) + Math.Abs(dj) != 1)
                        return (false, "Tướng chỉ được đi thẳng/ngang 1 ô!");
                    break;

                case 'A': // SĨ
                    if (piece.Color == 'R' && (ei < 7 || ei > 9 || ej < 3 || ej > 5))
                        return (false, "Sĩ Đỏ phải ở trong Cung!");
                    if (piece.Color == 'B' && (ei < 0 || ei > 2 || ej < 3 || ej > 5))
                        return (false, "Sĩ Đen phải ở trong Cung!");
                    if (Math.Abs(di) != 1 || Math.Abs(dj) != 1)
                        return (false, "Sĩ chỉ được đi chéo góc 1 ô!");
                    break;

                case 'B': // TƯỢNG
                    if (piece.Color == 'R' && ei < 5) return (false, "Tượng Đỏ không được qua sông!");
                    if (piece.Color == 'B' && ei > 4) return (false, "Tượng Đen không được qua sông!");
                    if (Math.Abs(di) != 2 || Math.Abs(dj) != 2) return (false, "Tượng phải đi chéo đúng 2 ô!");
                    if (Grid[si + di / 2, sj + dj / 2] != null) return (false, "Tượng bị cản chân ở giữa!");
                    break;

                case 'R': // XE
                    if (di != 0 && dj != 0) return (false, "Xe chỉ được đi thẳng hoặc ngang!");
                    if (di != 0)
                    {
                        int step = di > 0 ? 1 : -1;
                        for (int i = si + step; i != ei; i += step)
                            if (Grid[i, sj] != null) return (false, "Xe bị cản đường dọc!");
                    }
                    if (dj != 0)
                    {
                        int step = dj > 0 ? 1 : -1;
                        for (int j = sj + step; j != ej; j += step)
                            if (Grid[si, j] != null) return (false, "Xe bị cản đường ngang!");
                    }
                    break;

                case 'N': // MÃ
                    if (!((Math.Abs(di) == 2 && Math.Abs(dj) == 1) || (Math.Abs(di) == 1 && Math.Abs(dj) == 2)))
                        return (false, "Mã phải đi theo hình chữ L!");
                    if (Math.Abs(di) == 2 && Grid[si + di / 2, sj] != null) return (false, "Mã bị cản chân dọc!");
                    if (Math.Abs(dj) == 2 && Grid[si, sj + dj / 2] != null) return (false, "Mã bị cản chân ngang!");
                    break;

                case 'C': // PHÁO
                    if (di != 0 && dj != 0) return (false, "Pháo chỉ đi thẳng hoặc ngang!");
                    int count = 0;
                    if (di != 0)
                    {
                        int step = di > 0 ? 1 : -1;
                        for (int i = si + step; i != ei; i += step)
                            if (Grid[i, sj] != null) count++;
                    }
                    if (dj != 0)
                    {
                        int step = dj > 0 ? 1 : -1;
                        for (int j = sj + step; j != ej; j += step)
                            if (Grid[si, j] != null) count++;
                    }
                    if (target == null && count != 0) return (false, "Pháo đi trơn không được có quân cản!");
                    if (target != null && count != 1) return (false, "Pháo ăn quân phải gánh qua đúng 1 quân cản!");
                    break;

                case 'P': // TỐT
                    if (piece.Color == 'R')
                    {
                        if (di > 0) return (false, "Tốt không được đi lùi!");
                        if (si >= 5 && dj != 0) return (false, "Tốt chưa qua sông không được đi ngang!");
                    }
                    else
                    {
                        if (di < 0) return (false, "Tốt không được đi lùi!");
                        if (si <= 4 && dj != 0) return (false, "Tốt chưa qua sông không được đi ngang!");
                    }
                    if (Math.Abs(di) + Math.Abs(dj) != 1) return (false, "Tốt chỉ được tiến hoặc ngang 1 ô!");
                    break;
            }

            return (true, "Hợp lệ");
        }
    }

    // ==========================================
    // 3. LƯU & REPLAY (COMMAND PATTERN)
    // ==========================================
    class MoveCommand
    {
        private readonly Board _board;
        public int Si { get; }
        public int Sj { get; }
        public int Ei { get; }
        public int Ej { get; }
        private Piece _pieceMoved;
        private Piece _pieceCaptured;

        public MoveCommand(Board board, int si, int sj, int ei, int ej)
        {
            _board = board;
            Si = si; Sj = sj; Ei = ei; Ej = ej;
        }

        public void Execute()
        {
            _pieceMoved = _board.Grid[Si, Sj];
            _pieceCaptured = _board.Grid[Ei, Ej];

            _board.Grid[Ei, Ej] = _pieceMoved;
            _board.Grid[Si, Sj] = null;
        }

        public void Undo()
        {
            _board.Grid[Si, Sj] = _pieceMoved;
            _board.Grid[Ei, Ej] = _pieceCaptured;
        }
    }

    // ==========================================
    // 4. ĐỒNG HỒ & QUẢN LÝ LƯỢT CHƠI (ENGINE)
    // ==========================================
    class GameEngine
    {
        private Board _board;
        private char _turn; 
        private readonly Stack<MoveCommand> _history;
        private double _redTimeLeft;
        private double _blackTimeLeft;
        private const string SaveFileName = "chess_history.txt";

        public GameEngine()
        {
            _board = new Board();
            _turn = 'R'; 
            _history = new Stack<MoveCommand>();
            _redTimeLeft = 300.0; // Quỹ thời gian 5 phút (300 giây)
            _blackTimeLeft = 300.0;
        }

        private void SwitchTurn()
        {
            _turn = _turn == 'R' ? 'B' : 'R';
        }

        private void SaveGame()
        {
            using (StreamWriter sw = new StreamWriter(SaveFileName))
            {
                var commands = _history.ToArray();
                Array.Reverse(commands);
                foreach (var cmd in commands)
                {
                    sw.WriteLine($"{cmd.Si},{cmd.Sj},{cmd.Ei},{cmd.Ej}");
                }
            }
            Console.WriteLine("💾 Đã lưu lịch sử trận đấu thành công!");
            Thread.Sleep(1500);
        }

        private void ReplayGame()
        {
            if (!File.Exists(SaveFileName))
            {
                Console.WriteLine("❌ Không tìm thấy tệp dữ liệu lưu trận đấu!");
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine("🔄 Đang chuẩn bị Replay trận đấu...");
            _board = new Board();
            _board.Display();
            Thread.Sleep(1000);

            string[] lines = File.ReadAllLines(SaveFileName);
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split(',');
                int si = int.Parse(parts[0]);
                int sj = int.Parse(parts[1]);
                int ei = int.Parse(parts[2]);
                int ej = int.Parse(parts[3]);

                MoveCommand cmd = new MoveCommand(_board, si, sj, ei, ej);
                cmd.Execute();
                _board.Display();
                Console.WriteLine($"🎬 Replay nước đi: ({si},{sj}) -> ({ei},{ej})");
                Thread.Sleep(1500); 
            }

            Console.WriteLine("🎉 Kết thúc quá trình Replay!");
            Console.Write("Nhấn phím bất kỳ để khởi động lại trò chơi...");
            Console.ReadKey();
            ResetGame();
        }

        private void ResetGame()
        {
            _board = new Board();
            _turn = 'R';
            _history.Clear();
            _redTimeLeft = 300.0;
            _blackTimeLeft = 300.0;
        }

        public void Play()
        {
            while (true)
            {
                _board.Display();
                Console.WriteLine($"👉 LƯỢT ĐI: {(_turn == 'R' ? "ĐỎ (Chữ Hoa)" : "ĐEN (Chữ Thường)")}");
                Console.WriteLine($"⏳ Thời gian còn lại -> ĐỎ: {(int)Math.Max(0, _redTimeLeft)}s | ĐEN: {(int)Math.Max(0, _blackTimeLeft)}s");
                Console.WriteLine("💡 Lệnh đặc biệt: 'u' (Undo) | 'save' (Lưu) | 'replay' (Phát lại) | 'exit' (Thoát)");
                Console.Write("Nhập nước đi (Dòng,Cột Dòng,Cột - VD: 9,1 7,2): ");

                DateTime startTime = DateTime.Now;
                string input = Console.ReadLine()?.Trim();
                TimeSpan elapsed = DateTime.Now - startTime;

                if (_turn == 'R') _redTimeLeft -= elapsed.TotalSeconds;
                else _blackTimeLeft -= elapsed.TotalSeconds;

                if (_redTimeLeft <= 0 || _blackTimeLeft <= 0)
                {
                    Console.WriteLine($"⏱️ Hết giờ! Phe {(_redTimeLeft <= 0 ? "ĐỎ" : "ĐEN")} đã thua cuộc.");
                    break;
                }

                if (string.IsNullOrEmpty(input)) continue;

                if (input.ToLower() == "exit") break;
                if (input.ToLower() == "save") { SaveGame(); continue; }
                if (input.ToLower() == "replay") { ReplayGame(); continue; }
                if (input.ToLower() == "u")
                {
                    if (_history.Count > 0)
                    {
                        MoveCommand lastCmd = _history.Pop();
                        lastCmd.Undo();
                        SwitchTurn();
                    }
                    else
                    {
                        Console.WriteLine("⚠️ Không có nước đi nào để hoàn tác!");
                        Thread.Sleep(1000);
                    }
                    continue;
                }

                try
                {
                    string[] parts = input.Split(' ');
                    string[] startPos = parts[0].Split(',');
                    string[] endPos = parts[1].Split(',');

                    int si = int.Parse(startPos[0]);
                    int sj = int.Parse(startPos[1]);
                    int ei = int.Parse(endPos[0]);
                    int ej = int.Parse(endPos[1]);

                    Piece currentPiece = _board.Grid[si, sj];
                    if (currentPiece == null || currentPiece.Color != _turn)
                    {
                        Console.WriteLine("⚠️ Sai lượt hoặc vị trí trống! Vui lòng chọn đúng quân của mình.");
                        Thread.Sleep(1500);
                        continue;
                    }

                    var (isValid, errorMsg) = _board.IsValidMove(si, sj, ei, ej);
                    if (isValid)
                    {
                        MoveCommand cmd = new MoveCommand(_board, si, sj, ei, ej);
                        cmd.Execute();
                        _history.Push(cmd);
                        SwitchTurn();
                    }
                    else
                    {
                        Console.WriteLine($"❌ Nước đi bất hợp lệ: {errorMsg}");
                        Thread.Sleep(1500);
                    }
                }
                catch
                {
                    Console.WriteLine("⚠️ Nhập sai định dạng! Hãy nhập dạng: 9,1 7,2");
                    Thread.Sleep(1500);
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            GameEngine game = new GameEngine();
            game.Play();
        }
    }
}
