using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → TAR.BZ2.</summary>
public sealed class MsiToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to TAR.BZ2";
}
