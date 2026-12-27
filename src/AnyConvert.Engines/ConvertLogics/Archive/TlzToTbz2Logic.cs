using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → TAR.BZ2.</summary>
public sealed class TlzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to TAR.BZ2";
}
