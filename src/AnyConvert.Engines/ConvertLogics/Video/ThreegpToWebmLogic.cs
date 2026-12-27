using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → WEBM.</summary>
public sealed class ThreegpToWebmLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to WEBM";
}
