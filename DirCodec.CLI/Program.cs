using System;
using EnDeCodeDirInfo;
using static EnDeCodeDirInfo.EnDeCodeDirInfo;

class Program
{
    static void PrintUsage()
    {
        Console.WriteLine("DirCodec CLI");
        Console.WriteLine("Cách dùng:");
        Console.WriteLine("  Encode thư mục: dotnet run --project DirCodec.CLI -- encode <path>");
        Console.WriteLine("  Decode chuỗi : dotnet run --project DirCodec.CLI -- decode '<S>'");
        Console.WriteLine();
        Console.WriteLine("Ví dụ:");
        Console.WriteLine("  dotnet run --project DirCodec.CLI -- encode /home/user/Data");
        Console.WriteLine("  dotnet run --project DirCodec.CLI -- decode '$3;Text;0;Doc;0;readme.txt;1#'");
    }

    static int Main(string[] args)
    {
        try
        {
            if (args.Length < 2)
            {
                PrintUsage();
                return 1;
            }

            var cmd = args[0].ToLowerInvariant();

            switch (cmd)
            {
                case "encode":
                    {
                        var path = args[1];
                        var s = encode(path);
                        Console.WriteLine(s);
                        return 0;
                    }
                case "decode":
                    {
                        var S = args[1];
                        var listing = decode(S);
                        Console.WriteLine(listing);
                        return 0;
                    }
                default:
                    PrintUsage();
                    return 1;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("LỖI: " + ex.Message);
            return 2;
        }
    }
}
