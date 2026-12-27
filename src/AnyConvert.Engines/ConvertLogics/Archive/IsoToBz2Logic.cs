using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → BZ2.</summary>
public sealed class IsoToBz2Logic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to BZ2";
}
