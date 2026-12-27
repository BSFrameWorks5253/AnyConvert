using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → MicroDVD.</summary>
public sealed class VttToSubLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "sub";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to MicroDVD";
}
