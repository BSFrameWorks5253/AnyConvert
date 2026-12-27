using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Modrinth modpack.</summary>
public sealed class MsiToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Modrinth modpack";
}
