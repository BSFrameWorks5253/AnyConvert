using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → TAR.BZ2.</summary>
public sealed class LzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to TAR.BZ2";
}
