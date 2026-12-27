using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for MicroDVD → WebVTT.</summary>
public sealed class SubToVttLogic : ConversionPairLogicBase
{
    public override string From => "sub";
    public override string To => "vtt";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "MicroDVD to WebVTT";
}
