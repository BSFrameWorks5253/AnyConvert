using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → 3GP.</summary>
public sealed class WtvToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to 3GP";
}
