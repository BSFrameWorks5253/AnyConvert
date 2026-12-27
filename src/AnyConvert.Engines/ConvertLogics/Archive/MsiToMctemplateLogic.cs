using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for MSI (Windows Installer) → Minecraft world template.</summary>
public sealed class MsiToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "msi";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "MSI (Windows Installer) to Minecraft world template";
}
