using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → TTML.</summary>
public sealed class KrcToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to TTML";
}
