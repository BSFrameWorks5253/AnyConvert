using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → TAR.BZ2.</summary>
public sealed class GmaToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to TAR.BZ2";
}
