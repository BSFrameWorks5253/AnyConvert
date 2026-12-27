using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → ASS.</summary>
public sealed class TtmlToAssLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to ASS";
}
