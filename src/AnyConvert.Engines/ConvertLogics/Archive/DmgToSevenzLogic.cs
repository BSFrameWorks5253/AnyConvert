using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → 7Z.</summary>
public sealed class DmgToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to 7Z";
}
