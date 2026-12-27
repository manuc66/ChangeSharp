using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ChangeSharp.VersionPropagation;

public class MSBuildVersionHandler : IVersionPropagationHandler
{
    public bool CanHandle(VersionTargetConfig target)
    {
        if (target.Type?.Equals("msbuild", StringComparison.OrdinalIgnoreCase) == true) return true;
        if (!string.IsNullOrEmpty(target.Type)) return false;

        var ext = Path.GetExtension(target.Path).ToLowerInvariant();
        return ext == ".csproj" || ext == ".props" || ext == ".targets";
    }

    public string? UpdateVersion(string basePath, VersionTargetConfig target, string nextVersion)
    {
        string fullPath = Path.Combine(basePath, target.Path);
        if (!File.Exists(fullPath))
            return $"MSBuild version target not found: {target.Path}";

        var format = TextFileFormat.Read(fullPath, out string original);

        XDocument doc;
        using (var reader = new StringReader(original))
        using (var xmlReader = XmlReader.Create(reader, new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        }))
        {
            doc = XDocument.Load(xmlReader, LoadOptions.PreserveWhitespace);
        }

        var versionElements = doc.Descendants("Version").ToList();
        var versionPrefixElements = doc.Descendants("VersionPrefix").ToList();

        if (!versionElements.Any() && !versionPrefixElements.Any())
        {
            // Never create <Version> in projects that rely on centralized versioning
            // (e.g. Directory.Build.props or /p:Version=... injected in CI).
            return $"MSBuild version target has no <Version> or <VersionPrefix> element: {target.Path} " +
                   "(skipped; add the element explicitly to opt in).";
        }

        foreach (var el in versionElements) el.Value = nextVersion;
        foreach (var el in versionPrefixElements) el.Value = nextVersion;

        using var output = new MemoryStream();
        var settings = new XmlWriterSettings
        {
            Encoding = format.Encoding,
            OmitXmlDeclaration = doc.Declaration == null,
            Indent = false,
            NewLineHandling = NewLineHandling.None
        };
        using (var writer = XmlWriter.Create(output, settings))
        {
            doc.Save(writer);
        }

        // XmlReader normalizes CRLF to LF per the XML spec; restore the original line endings.
        byte[] written = output.ToArray();
        byte[] preamble = format.Encoding.GetPreamble();
        string serialized = format.Encoding.GetString(written, preamble.Length, written.Length - preamble.Length);
        byte[] body = format.Encoding.GetBytes(TextFileFormat.NormalizeLineEndings(serialized, format.NewLine));

        byte[] finalBytes = new byte[preamble.Length + body.Length];
        Buffer.BlockCopy(preamble, 0, finalBytes, 0, preamble.Length);
        Buffer.BlockCopy(body, 0, finalBytes, preamble.Length, body.Length);
        File.WriteAllBytes(fullPath, finalBytes);
        return null;
    }
}
