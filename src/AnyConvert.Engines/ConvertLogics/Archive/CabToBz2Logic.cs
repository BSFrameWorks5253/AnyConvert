using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → BZ2.</summary>
public sealed class CabToBz2Logic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "bz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to BZ2";
}
