using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → BZ2.</summary>
public sealed class TzstToBz2Logic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to BZ2";
}
