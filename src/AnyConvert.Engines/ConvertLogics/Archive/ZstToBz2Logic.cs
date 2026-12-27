using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → BZ2.</summary>
public sealed class ZstToBz2Logic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to BZ2";
}
