using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → TAR.XZ.</summary>
public sealed class MsiToTxzLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to TAR.XZ";
}
