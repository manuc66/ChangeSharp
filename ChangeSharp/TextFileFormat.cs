using System.Text;

namespace ChangeSharp;

/// <summary>
/// Captures the encoding (BOM or not) and line-ending style of a text file so
/// that writes do not introduce spurious diffs on existing repositories.
/// </summary>
internal readonly record struct TextFileFormat(Encoding Encoding, bool HasBom, string NewLine)
{
    private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);
    private static readonly UTF8Encoding Utf8Bom = new(encoderShouldEmitUTF8Identifier: true);

    public static TextFileFormat Default => new(Utf8NoBom, false, "\n");

    public static string DetectNewLine(string content) =>
        content.Contains("\r\n") ? "\r\n" : "\n";

    public static TextFileFormat Detect(string content, bool hasBom = false, Encoding? encoding = null) =>
        new(encoding ?? (hasBom ? Utf8Bom : Utf8NoBom), hasBom, DetectNewLine(content));

    public static TextFileFormat Read(string path, out string content)
    {
        byte[] bytes = File.ReadAllBytes(path);
        Encoding encoding = Utf8NoBom;
        bool hasBom = false;
        int offset = 0;

        if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
        {
            encoding = Utf8Bom;
            hasBom = true;
            offset = 3;
        }
        else if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
        {
            encoding = Encoding.Unicode;
            hasBom = true;
            offset = 2;
        }
        else if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
        {
            encoding = Encoding.BigEndianUnicode;
            hasBom = true;
            offset = 2;
        }

        content = encoding.GetString(bytes, offset, bytes.Length - offset);
        return Detect(content, hasBom, encoding);
    }

    public static string NormalizeLineEndings(string content, string newLine) =>
        newLine == "\r\n"
            ? content.Replace("\r\n", "\n").Replace("\n", "\r\n")
            : content.Replace("\r\n", "\n");

    public void Write(string path, string content) =>
        File.WriteAllText(path, NormalizeLineEndings(content, NewLine), Encoding);

    /// <summary>Writes a new file using UTF-8 without BOM and LF line endings.</summary>
    public static void WriteNew(string path, string content) => Default.Write(path, content);

    /// <summary>Writes an existing file while preserving its detected BOM and line endings.</summary>
    public static void UpdateExisting(string path, string content)
    {
        var format = File.Exists(path) ? Read(path, out _) : Default;
        format.Write(path, content);
    }
}
