using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== MENU BÀI TẬP (18 → 41) ===");
            for (int i = 18; i <= 41; i++)
                Console.WriteLine($"{i}. Bài {i}");
            Console.WriteLine("99. Chạy tất cả lần lượt (18 → 41)");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn (số): ");

            int choice = ReadInt("");
            if (choice == 0) break;
            Console.WriteLine();

            if (choice == 99)
            {
                Ex18();
                Ex19();
                Ex20();
                Ex21();
                Ex22();
                Ex23();
                Ex24();
                Ex25();
                Ex26();
                Ex27();
                Ex28();
                Ex29();
                Ex30();
                Ex31();
                Ex32();
                Ex33();
                Ex34();
                Ex35();
                Ex36();
                Ex37();
                Ex38();
                Ex39();
                Ex40();
                Ex41();
            }
            else
            {
                switch (choice)
                {
                    case 18: Ex18(); break;
                    case 19: Ex19(); break;
                    case 20: Ex20(); break;
                    case 21: Ex21(); break;
                    case 22: Ex22(); break;
                    case 23: Ex23(); break;
                    case 24: Ex24(); break;
                    case 25: Ex25(); break;
                    case 26: Ex26(); break;
                    case 27: Ex27(); break;
                    case 28: Ex28(); break;
                    case 29: Ex29(); break;
                    case 30: Ex30(); break;
                    case 31: Ex31(); break;
                    case 32: Ex32(); break;
                    case 33: Ex33(); break;
                    case 34: Ex34(); break;
                    case 35: Ex35(); break;
                    case 36: Ex36(); break;
                    case 37: Ex37(); break;
                    case 38: Ex38(); break;
                    case 39: Ex39(); break;
                    case 40: Ex40(); break;
                    case 41: Ex41(); break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ.");
                        break;
                }
            }

            Console.WriteLine("\nNhấn Enter để quay lại menu...");
            Console.ReadLine();
            Console.Clear();
        }
    }

    // ================= Helper =================
    static int ReadInt(string prompt)
    {
        if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
        while (true)
        {
            string s = Console.ReadLine();
            if (int.TryParse(s, out int x)) return x;
            Console.Write("Giá trị không hợp lệ, nhập lại: ");
        }
    }

    static int[,] ReadMatrix(int rows, int cols, string name = "ma trận")
    {
        int[,] m = new int[rows, cols];
        Console.WriteLine($"Nhập {rows * cols} phần tử cho {name} ({rows} x {cols}):");
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"[{i},{j}] = ");
                m[i, j] = ReadInt("");
            }
        return m;
    }

    static void PrintMatrix(int[,] m)
    {
        int r = m.GetLength(0), c = m.GetLength(1);
        for (int i = 0; i < r; i++)
        {
            for (int j = 0; j < c; j++)
                Console.Write(m[i, j] + " ");
            Console.WriteLine();
        }
    }

    static int[] ReadArray(string name = "mảng")
    {
        Console.Write($"Nhập độ dài {name}: ");
        int n = ReadInt("");
        int[] a = new int[n];
        Console.WriteLine($"Nhập {n} phần tử cho {name}:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"[{i}] = ");
            a[i] = ReadInt("");
        }
        return a;
    }

    static void PrintArray(int[] a)
    {
        Console.WriteLine(string.Join(" ", a));
    }

    // ================ Exercises ================
    // 18
    static void Ex18()
    {
        Console.WriteLine("=== Bài 18: In ma trận 3x3 ===");
        int[,] a = ReadMatrix(3, 3, "ma trận 3x3");
        Console.WriteLine("\nMa trận:");
        PrintMatrix(a);
    }

    // 19
    static void Ex19()
    {
        Console.WriteLine("=== Bài 19: Cộng hai ma trận vuông (n < 5) ===");
        int n;
        do { Console.Write("Nhập n (1..4): "); n = ReadInt(""); } while (n <= 0 || n >= 5);
        int[,] A = ReadMatrix(n, n, "ma trận A");
        int[,] B = ReadMatrix(n, n, "ma trận B");
        int[,] C = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++) C[i, j] = A[i, j] + B[i, j];
        Console.WriteLine("\nA + B =");
        PrintMatrix(C);
    }

    // 20
    static void Ex20()
    {
        Console.WriteLine("=== Bài 20: Trừ hai ma trận vuông (n < 5) ===");
        int n;
        do { Console.Write("Nhập n (1..4): "); n = ReadInt(""); } while (n <= 0 || n >= 5);
        int[,] A = ReadMatrix(n, n, "ma trận A");
        int[,] B = ReadMatrix(n, n, "ma trận B");
        int[,] D = new int[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++) D[i, j] = A[i, j] - B[i, j];
        Console.WriteLine("\nA - B =");
        PrintMatrix(D);
    }

    // 21
    static void Ex21()
    {
        Console.WriteLine("=== Bài 21: Nhân hai ma trận ===");
        Console.WriteLine("Ma trận 1:");
        int r1 = ReadInt("Rows m1 = ");
        int c1 = ReadInt("Cols m1 = ");
        Console.WriteLine("Ma trận 2:");
        int r2 = ReadInt("Rows m2 = ");
        int c2 = ReadInt("Cols m2 = ");
        if (c1 != r2) { Console.WriteLine("Không thể nhân: cột m1 != hàng m2"); return; }
        int[,] A = ReadMatrix(r1, c1, "A");
        int[,] B = ReadMatrix(r2, c2, "B");
        int[,] C = new int[r1, c2];
        for (int i = 0; i < r1; i++)
            for (int j = 0; j < c2; j++)
            {
                int sum = 0;
                for (int k = 0; k < c1; k++) sum += A[i, k] * B[k, j];
                C[i, j] = sum;
            }
        Console.WriteLine("\nA * B =");
        PrintMatrix(C);
    }

    // 22
    static void Ex22()
    {
        Console.WriteLine("=== Bài 22: Transpose ===");
        int r = ReadInt("Rows = ");
        int c = ReadInt("Cols = ");
        int[,] A = ReadMatrix(r, c, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int[,] T = new int[c, r];
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++) T[j, i] = A[i, j];
        Console.WriteLine("\nA^T:");
        PrintMatrix(T);
    }

    // 23
    static void Ex23()
    {
        Console.WriteLine("=== Bài 23: Tổng đường chéo chính ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int sum = 0;
        for (int i = 0; i < n; i++) sum += A[i, i];
        Console.WriteLine($"\nTổng đường chéo chính = {sum}");
    }

    // 24
    static void Ex24()
    {
        Console.WriteLine("=== Bài 24: Tổng đường chéo phụ ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int sum = 0;
        for (int i = 0; i < n; i++) sum += A[i, n - 1 - i];
        Console.WriteLine($"\nTổng đường chéo phụ = {sum}");
    }

    // 25
    static void Ex25()
    {
        Console.WriteLine("=== Bài 25: Tổng từng hàng và từng cột ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int[] colSum = new int[n];
        Console.WriteLine("\nIn ma trận + tổng hàng (cuối dòng):");
        for (int i = 0; i < n; i++)
        {
            int rowSum = 0;
            for (int j = 0; j < n; j++)
            {
                Console.Write(A[i, j] + " ");
                rowSum += A[i, j];
                colSum[j] += A[i, j];
            }
            Console.Write($"| rowSum = {rowSum}");
            Console.WriteLine();
        }
        Console.Write("Tổng các cột: ");
        Console.WriteLine(string.Join(" ", colSum));
    }

    // 26
    static void Ex26()
    {
        Console.WriteLine("=== Bài 26: Đặt 0 cho phần tử dưới đường chéo chính ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nMa trận sau khi đặt 0 cho i>j:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write((i > j ? 0 : A[i, j]) + " ");
            Console.WriteLine();
        }
    }

    // 27
    static void Ex27()
    {
        Console.WriteLine("=== Bài 27: Đặt 0 cho phần tử trên đường chéo chính ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nMa trận sau khi đặt 0 cho i<j:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                Console.Write((i < j ? 0 : A[i, j]) + " ");
            Console.WriteLine();
        }
    }

    // 28 determinant 3x3
    static void Ex28()
    {
        Console.WriteLine("=== Bài 28: Tính định thức ma trận 3x3 ===");
        Console.WriteLine("Nhập ma trận 3x3:");
        int[,] A = ReadMatrix(3, 3, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int det =
            A[0, 0] * (A[1, 1] * A[2, 2] - A[1, 2] * A[2, 1]) -
            A[0, 1] * (A[1, 0] * A[2, 2] - A[1, 2] * A[2, 0]) +
            A[0, 2] * (A[1, 0] * A[2, 1] - A[1, 1] * A[2, 0]);
        Console.WriteLine($"\nDeterminant = {det}");
    }

    // 29 sparse matrix
    static void Ex29()
    {
        Console.WriteLine("=== Bài 29: Kiểm tra sparse matrix ===");
        int r = ReadInt("Rows = ");
        int c = ReadInt("Cols = ");
        int[,] A = ReadMatrix(r, c, "A");
        Console.WriteLine("\nA:");
        PrintMatrix(A);
        int zeros = 0;
        for (int i = 0; i < r; i++)
            for (int j = 0; j < c; j++)
                if (A[i, j] == 0) zeros++;
        Console.WriteLine($"\nSố phần tử zero = {zeros}");
        if (zeros > (r * c) / 2)
            Console.WriteLine("Ma trận là sparse matrix.");
        else
            Console.WriteLine("Ma trận không phải sparse matrix.");
    }

    // 30 equality of two matrices
    static void Ex30()
    {
        Console.WriteLine("=== Bài 30: Kiểm tra hai ma trận bằng nhau ===");
        Console.WriteLine("Ma trận 1:");
        int r1 = ReadInt("Rows = "); int c1 = ReadInt("Cols = ");
        Console.WriteLine("Ma trận 2:");
        int r2 = ReadInt("Rows = "); int c2 = ReadInt("Cols = ");
        if (r1 != r2 || c1 != c2) { Console.WriteLine("Kích thước khác nhau -> không bằng."); return; }
        int[,] A = ReadMatrix(r1, c1, "A");
        int[,] B = ReadMatrix(r2, c2, "B");
        Console.WriteLine("\nA:"); PrintMatrix(A);
        Console.WriteLine("\nB:"); PrintMatrix(B);
        bool equal = true;
        for (int i = 0; i < r1 && equal; i++)
            for (int j = 0; j < c1; j++)
                if (A[i, j] != B[i, j]) { equal = false; break; }
        Console.WriteLine(equal ? "\nTwo matrices are equal." : "\nTwo matrices are NOT equal.");
    }

    // 31 identity matrix
    static void Ex31()
    {
        Console.WriteLine("=== Bài 31: Kiểm tra Identity Matrix ===");
        int n = ReadInt("n = ");
        int[,] A = ReadMatrix(n, n, "A");
        Console.WriteLine("\nA:"); PrintMatrix(A);
        bool isIdentity = true;
        for (int i = 0; i < n && isIdentity; i++)
            for (int j = 0; j < n; j++)
            {
                if (i == j && A[i, j] != 1) { isIdentity = false; break; }
                if (i != j && A[i, j] != 0) { isIdentity = false; break; }
            }
        Console.WriteLine(isIdentity ? "\nMatrix is an Identity Matrix." : "\nMatrix is NOT an Identity Matrix.");
    }

    // 32 get only odd values
    static void Ex32()
    {
        Console.WriteLine("=== Bài 32: Lấy các giá trị lẻ trong mảng ===");
        int[] a = ReadArray("mảng");
        Console.WriteLine("\nOnly the odd values:");
        foreach (var x in a)
            if (x % 2 != 0) Console.WriteLine(x);
    }

    // 33 remove duplicates (preserve order)
    static void Ex33()
    {
        Console.WriteLine("=== Bài 33: Loại bỏ phần tử trùng lặp (preserve order) ===");
        int[] a = ReadArray("mảng (số nguyên)");
        List<int> outList = new List<int>();
        HashSet<int> seen = new HashSet<int>();
        foreach (var x in a)
        {
            if (!seen.Contains(x)) { outList.Add(x); seen.Add(x); }
        }
        Console.WriteLine("\nAfter removing duplicates:");
        Console.WriteLine(string.Join(" ", outList));
    }

    // 34 missing number between 10 and 20
    static void Ex34()
    {
        Console.WriteLine("=== Bài 34: Tìm số bị thiếu trong dãy 10..20 ===");
        Console.WriteLine("Nhập các phần tử (dãy dự kiến trong 10..20):");
        int[] a = ReadArray("mảng");
        HashSet<int> s = new HashSet<int>(a);
        int missing = 0;
        for (int v = 10; v <= 20; v++)
        {
            if (!s.Contains(v)) { missing = v; break; }
        }
        Console.WriteLine($"\nMissing number in (10..20): {missing}");
    }

    // 35 sum of two lowest negative numbers
    static void Ex35()
    {
        Console.WriteLine("=== Bài 35: Tổng hai số âm nhỏ nhất ===");
        int[] a = ReadArray("mảng");
        var negatives = a.Where(x => x < 0).OrderBy(x => x).ToArray(); // ascending: -14, -13...
        if (negatives.Length < 2) Console.WriteLine("Không đủ hai số âm trong mảng.");
        else
        {
            int sum = negatives[0] + negatives[1];
            Console.WriteLine($"\nSum of two lowest negative numbers = {sum}");
        }
    }

    // 36 consecutive check
    static void Ex36()
    {
        Console.WriteLine("=== Bài 36: Kiểm tra các số có liên tiếp hay không ===");
        int[] a = ReadArray("mảng");
        var uniq = a.Distinct().OrderBy(x => x).ToArray();
        bool isConsecutive = (uniq.Length > 0) && (uniq.Last() - uniq.First() + 1 == uniq.Length);
        Console.WriteLine($"\nAre numbers consecutive? {isConsecutive}");
    }

    // 37 smallest gap
    static void Ex37()
    {
        Console.WriteLine("=== Bài 37: Khoảng cách nhỏ nhất giữa các số ===");
        int[] a = ReadArray("mảng");
        if (a.Length < 2) { Console.WriteLine("Cần ít nhất 2 phần tử."); return; }
        var sorted = a.OrderBy(x => x).ToArray();
        int minGap = int.MaxValue;
        for (int i = 1; i < sorted.Length; i++)
            minGap = Math.Min(minGap, Math.Abs(sorted[i] - sorted[i - 1]));
        Console.WriteLine($"\nSmallest gap = {minGap}");
    }

    // 38 check digit present in array (search digit char inside numbers)
    static void Ex38()
    {
        Console.WriteLine("=== Bài 38: Kiểm tra chữ số có xuất hiện trong mảng số không ===");
        int[] a = ReadArray("mảng");
        Console.Write("Nhập chữ số (ví dụ: 1): ");
        string d = Console.ReadLine();
        if (string.IsNullOrEmpty(d)) { Console.WriteLine("Không nhập chữ số."); return; }
        bool present = a.Any(x => x.ToString().Contains(d));
        Console.WriteLine(present ? "\nPresent" : "\nNot present..!");
    }

    // 39 sum of primes in array
    static void Ex39()
    {
        Console.WriteLine("=== Bài 39: Tổng các số nguyên tố trong mảng ===");
        int[] a = ReadArray("mảng");
        int sum = a.Where(IsPrime).Sum();
        Console.WriteLine($"\nSum of prime numbers = {sum}");
    }

    static bool IsPrime(int n)
    {
        if (n <= 1) return false;
        if (n <= 3) return true;
        if (n % 2 == 0) return false;
        int r = (int)Math.Sqrt(n);
        for (int i = 3; i <= r; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    // 40 smallest positive integer not present
    static void Ex40()
    {
        Console.WriteLine("=== Bài 40: Số nguyên dương nhỏ nhất không có trong mảng ===");
        int[] a = ReadArray("mảng");
        HashSet<int> s = new HashSet<int>(a);
        int ans = 1;
        while (true)
        {
            if (!s.Contains(ans)) { Console.WriteLine($"\nSmallest missing positive integer = {ans}"); break; }
            ans++;
        }
    }

    // 41 find two numbers whose product equals given number
    static void Ex41()
    {
        Console.WriteLine("=== Bài 41: Tìm hai số có tích bằng num ===");
        int[] a = ReadArray("mảng");
        Console.Write("Nhập số mục tiêu (target product): ");
        int target = ReadInt("");
        var dict = new Dictionary<int, int>(); // value -> count
        foreach (var x in a)
            dict[x] = dict.ContainsKey(x) ? dict[x] + 1 : 1;

        bool found = false;
        foreach (var x in a)
        {
            if (x == 0)
            {
                if (target == 0 && dict[0] >= 2) { Console.WriteLine($"Pair: {0}, {0}"); found = true; break; }
                continue;
            }
            if (target % x != 0) continue;
            int y = target / x;
            if (dict.ContainsKey(y))
            {
                if (y == x && dict[x] < 2) continue; // need two occurrences
                Console.WriteLine($"Pair: {x}, {y}");
                found = true; break;
            }
        }
        if (!found) Console.WriteLine("No pair found.");
    }
}


