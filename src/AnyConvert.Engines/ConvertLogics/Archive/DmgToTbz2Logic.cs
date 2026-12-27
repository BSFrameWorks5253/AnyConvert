using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → TAR.BZ2.</summary>
public sealed class DmgToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to TAR.BZ2";
}
