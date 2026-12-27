using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WEBM → 3GP.</summary>
public sealed class WebmToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "webm";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WEBM to 3GP";
}
