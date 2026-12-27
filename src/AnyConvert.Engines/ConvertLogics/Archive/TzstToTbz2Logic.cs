using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → TAR.BZ2.</summary>
public sealed class TzstToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to TAR.BZ2";
}
