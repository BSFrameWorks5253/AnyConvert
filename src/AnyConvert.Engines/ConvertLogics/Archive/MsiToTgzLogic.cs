using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → TAR.GZ.</summary>
public sealed class MsiToTgzLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to TAR.GZ";
}
