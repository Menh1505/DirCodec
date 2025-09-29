# DirCodec - Directory Information Encoder/Decoder

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=.net&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-11.0-239120?logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**DirCodec** là một công cụ mã hóa và giải mã thông tin cấu trúc thư mục thành chuỗi văn bản có định dạng. Công cụ này hữu ích cho việc lưu trữ, truyền tải, hoặc chia sẻ thông tin cấu trúc thư mục một cách compact.

## 🚀 Tính năng

- **Encode**: Chuyển đổi cấu trúc thư mục thành chuỗi mã hóa
- **Decode**: Phục hồi thông tin cấu trúc từ chuỗi mã hóa
- **Sắp xếp thông minh**: Thư mục được liệt kê trước, sau đó đến file, cùng loại sắp xếp theo tên
- **Đơn giản và nhanh**: Chỉ đọc cấp 1 (không đệ quy)
- **Cross-platform**: Chạy trên Windows, Linux, macOS

## 📋 Yêu cầu hệ thống

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) hoặc cao hơn
- Hệ điều hành: Windows, Linux, macOS

## 🛠️ Cài đặt

### Clone repository
```bash
git clone <repository-url>
cd xulychuoivoicsharp
```

### Build project
```bash
dotnet build
```

### Chạy trực tiếp
```bash
dotnet run --project DirCodec.CLI -- <command> <arguments>
```

### Build để phân phối
```bash
dotnet publish -c Release -r win-x64 --self-contained false
dotnet publish -c Release -r linux-x64 --self-contained false
dotnet publish -c Release -r osx-x64 --self-contained false
```

## 📚 Sử dụng

### Cú pháp cơ bản
```bash
dotnet run --project DirCodec.CLI -- <command> <arguments>
```

### Commands

#### Encode - Mã hóa thư mục
Chuyển đổi cấu trúc thư mục thành chuỗi mã hóa:

```bash
dotnet run --project DirCodec.CLI -- encode <đường_dẫn_thư_mục>
```

**Ví dụ:**
```bash
dotnet run --project DirCodec.CLI -- encode /home/user/Documents
# Output: $3;Projects;0;Photos;0;readme.txt;1#
```

#### Decode - Giải mã chuỗi
Phục hồi thông tin cấu trúc từ chuỗi mã hóa:

```bash
dotnet run --project DirCodec.CLI -- decode '<chuỗi_mã_hóa>'
```

**Ví dụ:**
```bash
dotnet run --project DirCodec.CLI -- decode '$3;Projects;0;Photos;0;readme.txt;1#'
# Output:
# Tổng mục: 3
# Folder : Projects
# Folder : Photos
# File   : readme.txt
```

## 🔧 Định dạng mã hóa

Chuỗi mã hóa có định dạng:
```
$<số_lượng>;<tên_1>;<loại_1>;<tên_2>;<loại_2>;...#
```

- **$**: Ký tự bắt đầu
- **số_lượng**: Tổng số mục (thư mục + file)
- **tên_i**: Tên của mục thứ i
- **loại_i**: `0` cho thư mục, `1` cho file
- **#**: Ký tự kết thúc

**Quy tắc sắp xếp:**
1. Thư mục (loại = 0) được liệt kê trước
2. File (loại = 1) được liệt kê sau
3. Cùng loại được sắp xếp theo tên (không phân biệt hoa thường)

## 🏗️ Kiến trúc dự án

```
DirCodec.sln                      # Solution file
├── DirCodec.CLI/                 # Command Line Interface
│   ├── Program.cs                # Entry point và xử lý arguments
│   └── DirCodec.CLI.csproj       # Project file cho CLI
└── EnDeCodeDirInfo/              # Core library
    ├── Class1.cs                 # Logic encode/decode chính
    └── EnDeCodeDirInfo.csproj    # Project file cho library
```

### Thành phần chính

- **DirCodec.CLI**: Ứng dụng console cung cấp giao diện dòng lệnh
- **EnDeCodeDirInfo**: Thư viện core chứa logic mã hóa/giải mã

## 🧪 Ví dụ sử dụng

### Scenario 1: Mã hóa thư mục đơn giản
```bash
# Giả sử có thư mục MyFolder chứa:
# - Documents/ (thư mục)
# - Images/ (thư mục)  
# - config.txt (file)

dotnet run --project DirCodec.CLI -- encode ./MyFolder
# Output: $3;Documents;0;Images;0;config.txt;1#
```

### Scenario 2: Giải mã và hiển thị
```bash
dotnet run --project DirCodec.CLI -- decode '$3;Documents;0;Images;0;config.txt;1#'
# Output:
# Tổng mục: 3
# Folder : Documents
# Folder : Images
# File   : config.txt
```

### Scenario 3: Sử dụng trong script
```bash
#!/bin/bash
ENCODED=$(dotnet run --project DirCodec.CLI -- encode ./data)
echo "Encoded: $ENCODED"
dotnet run --project DirCodec.CLI -- decode "$ENCODED"
```

## ⚠️ Hạn chế và lưu ý

- **Ký tự đặc biệt**: Tên file/thư mục không được chứa `;`, `$`, `#`
- **Độ sâu**: Chỉ đọc cấp 1, không đệ quy vào thư mục con
- **Encoding**: Sử dụng UTF-8 mặc định
- **Case sensitivity**: Sắp xếp không phân biệt hoa thường

## 🔧 Development

### Cấu trúc code
```csharp
// Encode method signature
public static string encode(string path)

// Decode method signature  
public static string decode(string S)
```

### Chạy tests
```bash
dotnet test
```

### Code style
- Sử dụng C# naming conventions
- Enable nullable reference types
- Implicit usings enabled

## 🤝 Đóng góp

1. Fork project
2. Tạo feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Mở Pull Request

## 📝 License

Distributed under the MIT License. See `LICENSE` file for more information.

## 👥 Tác giả

- **[Tên của bạn]** - *Initial work* - [GitHub Profile](https://github.com/yourusername)

## 🙏 Acknowledgments

- Cảm ơn .NET team về framework tuyệt vời
- Inspiration từ các công cụ directory listing khác
- Community feedback và contributions

---

> 💡 **Tip**: Sử dụng DirCodec để nhanh chóng chia sẻ cấu trúc thư mục qua text, email, hoặc chat!
