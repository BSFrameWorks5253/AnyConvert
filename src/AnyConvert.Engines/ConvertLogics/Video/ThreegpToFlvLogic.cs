using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → FLV.</summary>
public sealed class ThreegpToFlvLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to FLV";
}
