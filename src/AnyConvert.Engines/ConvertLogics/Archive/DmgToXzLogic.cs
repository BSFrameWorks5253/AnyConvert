using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → XZ.</summary>
public sealed class DmgToXzLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to XZ";
}
