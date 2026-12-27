using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → GZ.</summary>
public sealed class DmgToGzLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to GZ";
}
