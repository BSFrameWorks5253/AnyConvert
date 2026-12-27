using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → TTML.</summary>
public sealed class SmiToTtmlLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "ttml";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to TTML";
}
