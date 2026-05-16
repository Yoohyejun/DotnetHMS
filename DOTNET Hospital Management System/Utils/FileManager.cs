using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace HospitalManagementSystem.Utils
{
    public static class FileManager
    {
        public static IEnumerable<string> ReadLines(string path)
        {
            if (!File.Exists(path)) yield break;
            using var sr = new StreamReader(path);
            string? line;
            while ((line = sr.ReadLine()) is not null)
            {
                if (!string.IsNullOrWhiteSpace(line)) yield return line;
            }
        }

        public static void AppendLine(string path, string line)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            using var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
            fs.Seek(0, SeekOrigin.End);

            bool needLeadingNewline = false;
            if (fs.Length > 0)
            {
                fs.Seek(-1, SeekOrigin.End);
                int last = fs.ReadByte();
                needLeadingNewline = last != (byte)'\n';
                fs.Seek(0, SeekOrigin.End);
            }

            using var sw = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), leaveOpen: true);
            if (needLeadingNewline) sw.WriteLine();
            sw.WriteLine(line);
            sw.Flush();
        }

        public static void WriteAll(string path, IEnumerable<string> lines)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllLines(path, lines, new UTF8Encoding(false));
        }
    }
}
