using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → BZ2.</summary>
public sealed class ZToBz2Logic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to BZ2";
}
