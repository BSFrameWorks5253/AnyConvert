using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → LRC.</summary>
public sealed class KrcToLrcLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "lrc";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to LRC";
}
