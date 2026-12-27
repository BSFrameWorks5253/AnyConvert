using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for WebVTT → SAMI.</summary>
public sealed class VttToSmiLogic : ConversionPairLogicBase
{
    public override string From => "vtt";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "WebVTT to SAMI";
}
