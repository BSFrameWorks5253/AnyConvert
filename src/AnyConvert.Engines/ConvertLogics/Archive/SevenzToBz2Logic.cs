using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → BZ2.</summary>
public sealed class SevenzToBz2Logic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to BZ2";
}
