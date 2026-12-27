using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → BZ2.</summary>
public sealed class ArjToBz2Logic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to BZ2";
}
