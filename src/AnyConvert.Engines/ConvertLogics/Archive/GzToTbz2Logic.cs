using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for GZ → TAR.BZ2.</summary>
public sealed class GzToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "gz";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "GZ to TAR.BZ2";
}
