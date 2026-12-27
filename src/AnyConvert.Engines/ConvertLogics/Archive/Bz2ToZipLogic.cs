using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → ZIP.</summary>
public sealed class Bz2ToZipLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to ZIP";
}
