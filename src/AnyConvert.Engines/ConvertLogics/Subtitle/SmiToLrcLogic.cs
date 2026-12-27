using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for SAMI → LRC.</summary>
public sealed class SmiToLrcLogic : ConversionPairLogicBase
{
    public override string From => "smi";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "SAMI to LRC";
}
