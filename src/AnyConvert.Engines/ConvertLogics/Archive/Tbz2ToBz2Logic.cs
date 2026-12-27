using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → BZ2.</summary>
public sealed class Tbz2ToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to BZ2";
}
