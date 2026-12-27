using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → TTML.</summary>
public sealed class AssToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to TTML";
}
