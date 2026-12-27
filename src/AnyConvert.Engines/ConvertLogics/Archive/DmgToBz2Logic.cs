using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → BZ2.</summary>
public sealed class DmgToBz2Logic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to BZ2";
}
