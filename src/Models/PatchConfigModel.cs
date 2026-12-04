using CommunityToolkit.Mvvm.ComponentModel;

namespace GeneralUpdate.Tools.Models;

public partial class PatchConfigModel : ObservableObject
{
    [ObservableProperty] private string _oldDirectory = "";
    [ObservableProperty] private string _newDirectory = "";
    [ObservableProperty] private string _packageName = "";
    [ObservableProperty] private string _version = "0.0.1";

    /// <summary>压缩包格式（可写格式扩展名，缺省 zip）。修改时联动 SupportsPassword。</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SupportsPassword))]
    private string _format = ".zip";

    /// <summary>
    /// 全部可写格式（GeneralZip；rar/iso/cab 只读不提供打包）。
    /// OSS 记录描述的是已有归档，单文件归档也在其中，故使用此全集。
    /// </summary>
    public static readonly string[] WritableFormats =
    [
        ".zip", ".7z", ".tar", ".tar.gz", ".tar.bz2", ".gz",
        ".bz2", ".xz", ".zst", ".lz4", ".br", ".cpio"
    ];

    /// <summary>
    /// 补丁打包可选格式。补丁源始终是目录，而单文件编解码（gz/bz2/xz/zst/lz4/br）
    /// 整包只有一个条目，写入第二个条目即抛 NotSupportedException，故不提供。
    /// </summary>
    public static readonly string[] DirectoryFormats =
    [
        ".zip", ".7z", ".tar", ".tar.gz", ".tar.bz2", ".cpio"
    ];

    /// <summary>
    /// 压缩包密码（明文，仅本地内存用于打包；随上传经 HTTPS 提交后服务端加密落库）。
    /// 仅 zip/7z 生效；长度为 0 表示不加密，任何非空密码（含纯空白）都原样使用。
    /// </summary>
    [ObservableProperty] private string _password = "";

    /// <summary>密码二次确认输入（仅 UI 校验用，不参与打包/上传）。</summary>
    [ObservableProperty] private string _passwordConfirm = "";

    /// <summary>当前格式是否支持加密（zip/7z），驱动密码框启用状态。</summary>
    public bool SupportsPassword => Format is ".zip" or ".7z";

    [ObservableProperty] private string _outputPath = "";
    [ObservableProperty] private bool _enableEncryptionCheck = true;
}
