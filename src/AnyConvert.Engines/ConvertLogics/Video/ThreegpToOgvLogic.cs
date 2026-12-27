using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → OGV.</summary>
public sealed class ThreegpToOgvLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to OGV";
}
