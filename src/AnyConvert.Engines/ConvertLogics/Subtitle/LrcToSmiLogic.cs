using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for LRC → SAMI.</summary>
public sealed class LrcToSmiLogic : ConversionPairLogicBase
{
    public override string From => "lrc";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "LRC to SAMI";
}
