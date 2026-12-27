using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → WebVTT.</summary>
public sealed class SmiToVttLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to WebVTT";
}
