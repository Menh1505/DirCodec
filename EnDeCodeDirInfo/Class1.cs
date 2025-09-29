using System;
using System.IO;
using System.Linq;
using System.Text;

namespace EnDeCodeDirInfo;

public static class EnDeCodeDirInfo
{
    /// <summary>
    /// MÃ HÓA thông tin thư mục P thành chuỗi S dạng:
    /// S = $"${count};name1;flag1;name2;flag2;...#"
    /// - flag: folder = 0, file = 1
    /// - Đọc MỨC 1 (không đệ quy), sắp xếp: folder trước, rồi file; cùng nhóm thì theo tên tăng dần.
    /// LƯU Ý: Tên không được chứa các ký tự đặc biệt: ';', '$', '#'
    /// </summary>
    public static string encode(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new ArgumentException("Path rỗng.");

        if (!Directory.Exists(path))
            throw new DirectoryNotFoundException($"Không tìm thấy thư mục: {path}");

        var di = new DirectoryInfo(path);

        // Lấy danh sách con trực tiếp (không đệ quy)
        var dirs = di.EnumerateDirectories();
        var files = di.EnumerateFiles();

        // Sắp xếp: folder trước rồi file; cùng loại theo tên
        var items = dirs
            .Select(d => new { Name = d.Name, Flag = 0 })
            .Concat(files.Select(f => new { Name = f.Name, Flag = 1 }))
            .OrderBy(x => x.Flag)        // 0 (folder) trước 1 (file)
            .ThenBy(x => x.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        // Kiểm tra ký tự đặc biệt (để đơn giản theo đề bài & ví dụ)
        foreach (var it in items)
        {
            if (it.Name.Contains(';') || it.Name.Contains('$') || it.Name.Contains('#'))
            {
                throw new InvalidOperationException(
                    $"Tên '{it.Name}' chứa ký tự đặc biệt (;, $, #). Vui lòng đổi tên hoặc tự mở rộng cơ chế escape.");
            }
        }

        var sb = new StringBuilder();
        sb.Append('$');
        sb.Append(items.Count);

        foreach (var it in items)
        {
            sb.Append(';').Append(it.Name).Append(';').Append(it.Flag);
        }

        sb.Append('#');
        return sb.ToString();
    }

    /// <summary>
    /// GIẢI MÃ chuỗi S, xuất danh sách folder/file (trả về chuỗi nhiều dòng để in ra màn hình).
    /// Định dạng đầu vào:
    /// - Bắt đầu bằng '$', kết thúc bằng '#'
    /// - Giữa là các thành phần ngăn bởi ';'
    ///   + phần đầu là số lượng N
    ///   + tiếp theo là N cặp: name ; flag
    /// </summary>
    public static string decode(string S)
    {
        if (string.IsNullOrWhiteSpace(S))
            throw new ArgumentException("Chuỗi S rỗng.");

        if (S[0] != '$' || S[^1] != '#')
            throw new FormatException("Chuỗi S phải bắt đầu bằng '$' và kết thúc bằng '#'.");

        // Bóc phần giữa
        var core = S.Substring(1, S.Length - 2); // bỏ $ và #
        var tokens = core.Split(';', StringSplitOptions.None);

        if (tokens.Length == 0)
            throw new FormatException("Chuỗi S không có dữ liệu.");

        if (!int.TryParse(tokens[0], out int count) || count < 0)
            throw new FormatException("Phần tử đầu tiên phải là số lượng hợp lệ.");

        // Sau phần tử đầu, phải có đúng count * 2 token (name, flag) theo cặp
        if (tokens.Length != 1 + count * 2)
            throw new FormatException($"Số token không khớp với count={count}.");

        var sb = new StringBuilder();
        sb.AppendLine($"Tổng mục: {count}");

        for (int i = 0; i < count; i++)
        {
            var name = tokens[1 + i * 2];
            var flagStr = tokens[1 + i * 2 + 1];

            if (flagStr != "0" && flagStr != "1")
                throw new FormatException($"Flag không hợp lệ tại mục {i + 1}: '{flagStr}' (chỉ nhận 0 hoặc 1).");

            bool isFile = (flagStr == "1");
            sb.AppendLine($"{(isFile ? "File  " : "Folder")} : {name}");
        }

        return sb.ToString();
    }
}
