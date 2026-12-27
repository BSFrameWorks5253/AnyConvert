using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → TAR.BZ2.</summary>
public sealed class Bz2ToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to TAR.BZ2";
}
