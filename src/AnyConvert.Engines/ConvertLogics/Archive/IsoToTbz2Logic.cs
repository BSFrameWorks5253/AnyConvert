using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → TAR.BZ2.</summary>
public sealed class IsoToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to TAR.BZ2";
}
