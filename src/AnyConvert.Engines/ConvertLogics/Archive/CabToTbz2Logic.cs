using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → TAR.BZ2.</summary>
public sealed class CabToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to TAR.BZ2";
}
