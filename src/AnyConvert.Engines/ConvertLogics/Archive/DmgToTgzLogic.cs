using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → TAR.GZ.</summary>
public sealed class DmgToTgzLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to TAR.GZ";
}
