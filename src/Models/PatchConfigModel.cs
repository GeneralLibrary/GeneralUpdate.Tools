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

    /// <summary>可选可写格式列表（GeneralZip；rar/iso/cab 只读不提供打包）。</summary>
    public static readonly string[] WritableFormats =
    [
        ".zip", ".7z", ".tar", ".tar.gz", ".tar.bz2", ".gz",
        ".bz2", ".xz", ".zst", ".lz4", ".br", ".cpio"
    ];

    /// <summary>
    /// 压缩包密码（明文，仅本地内存用于打包；随上传经 HTTPS 提交后服务端加密落库）。
    /// 仅 zip/7z 生效；为空表示不加密。
    /// </summary>
    [ObservableProperty] private string _password = "";

    /// <summary>密码二次确认输入（仅 UI 校验用，不参与打包/上传）。</summary>
    [ObservableProperty] private string _passwordConfirm = "";

    /// <summary>当前格式是否支持加密（zip/7z），驱动密码框启用状态。</summary>
    public bool SupportsPassword => Format is ".zip" or ".7z";

    [ObservableProperty] private string _outputPath = "";
    [ObservableProperty] private bool _enableEncryptionCheck = true;
}
