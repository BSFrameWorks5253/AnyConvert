using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → ZIP.</summary>
public sealed class DmgToZipLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to ZIP";
}
