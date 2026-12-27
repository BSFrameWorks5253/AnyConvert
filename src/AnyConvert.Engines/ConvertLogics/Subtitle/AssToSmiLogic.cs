using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → SAMI.</summary>
public sealed class AssToSmiLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to SAMI";
}
