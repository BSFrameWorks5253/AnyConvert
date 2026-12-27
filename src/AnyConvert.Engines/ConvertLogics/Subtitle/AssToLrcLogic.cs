using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for ASS → LRC.</summary>
public sealed class AssToLrcLogic : ConversionPairLogicBase
{
    public override string From => "ass";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "ASS to LRC";
}
