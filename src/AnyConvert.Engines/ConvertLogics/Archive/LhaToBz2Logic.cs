using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → BZ2.</summary>
public sealed class LhaToBz2Logic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to BZ2";
}
