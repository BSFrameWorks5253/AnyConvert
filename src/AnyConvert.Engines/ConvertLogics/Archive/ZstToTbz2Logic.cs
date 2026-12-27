using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → TAR.BZ2.</summary>
public sealed class ZstToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to TAR.BZ2";
}
