using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for TTML → SAMI.</summary>
public sealed class TtmlToSmiLogic : ConversionPairLogicBase
{
    public override string From => "ttml";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "TTML to SAMI";
}
