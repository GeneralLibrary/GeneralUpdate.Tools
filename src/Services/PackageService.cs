using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using GeneralUpdate.Core.Compress;
using GeneralUpdate.Core.Configuration;
using Newtonsoft.Json;

namespace GeneralUpdate.Tools.Services;

public class PackageService
{
    /// <summary>
    /// 压缩目录为更新包。基于 GeneralUpdate.Core 的 CompressProvider（GeneralZip 全格式）；
    /// 密码仅对支持加密写入的格式（zip/7z）生效，其它格式自动跳过。
    /// </summary>
    public async Task CompressDirectoryAsync(string sourceDir, string outputPath, string formatExtension = ".zip", string? password = null)
    {
        await Task.Run(() =>
        {
            var format = FormatExtensions.FromExtension(formatExtension, Format.Zip);
            CompressProvider.Compress(format, sourceDir, outputPath, false, System.Text.Encoding.UTF8, password);
        });
    }

    public async Task CreateManifestAsync(string zipPath, object manifest)
    {
        await Task.Run(() =>
        {
            var json = JsonConvert.SerializeObject(manifest, Formatting.Indented,
                new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            using var archive = ZipFile.Open(zipPath, ZipArchiveMode.Update);
            var entry = archive.CreateEntry("manifest.json", CompressionLevel.Optimal);
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(json);
        });
    }
}

public class HashService
{
    public async Task<string> ComputeHashAsync(string filePath)
    {
        return await Task.Run(() =>
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hash = sha256.ComputeHash(stream);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        });
    }
}