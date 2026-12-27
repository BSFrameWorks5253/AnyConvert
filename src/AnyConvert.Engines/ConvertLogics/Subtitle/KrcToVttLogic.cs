using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → WebVTT.</summary>
public sealed class KrcToVttLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to WebVTT";
}
