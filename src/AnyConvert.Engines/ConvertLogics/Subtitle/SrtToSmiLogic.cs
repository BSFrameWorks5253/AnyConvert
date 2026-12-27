using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SRT → SAMI.</summary>
public sealed class SrtToSmiLogic : ConversionPairLogicBase
{
    public override string From => "srt";
    public override string To => "smi";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SRT to SAMI";
}
