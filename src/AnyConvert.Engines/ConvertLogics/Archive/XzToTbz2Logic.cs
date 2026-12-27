using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → TAR.BZ2.</summary>
public sealed class XzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to TAR.BZ2";
}
