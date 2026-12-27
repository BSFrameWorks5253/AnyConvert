using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → DV.</summary>
public sealed class ThreegpToDvLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to DV";
}
