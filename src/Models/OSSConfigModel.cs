using CommunityToolkit.Mvvm.ComponentModel;

namespace GeneralUpdate.Tools.Models;

public partial class OSSConfigModel : ObservableObject
{
    [ObservableProperty] private string _packetName = "Packet";
    [ObservableProperty] private string _hash = "";
    [ObservableProperty] private string _version = "0.0.1";
    [ObservableProperty] private string _url = "http://127.0.0.1";
    [ObservableProperty] private string _releaseDate = "";

    /// <summary>
    /// 压缩包格式扩展名（GeneralUpdate.Core 11+ 的 versions.json 支持 Format 字段；
    /// 缺省 .zip 兼容旧客户端）。导出 JSON 时序列化为 PascalCase "Format"，与服务端契约一致。
    /// </summary>
    [ObservableProperty] private string _format = ".zip";

    /// <summary>
    /// 压缩包密码（明文，开发者自管；仅 zip/7z 生效）。导出 JSON 时序列化为 PascalCase "Password"。
    /// 留空则不写入该字段。
    /// </summary>
    [ObservableProperty] private string _password = "";
}
