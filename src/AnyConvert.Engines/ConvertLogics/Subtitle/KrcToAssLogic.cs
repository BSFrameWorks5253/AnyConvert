using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Subtitle;

/// <summary>Conversion logic script for KRC → ASS.</summary>
public sealed class KrcToAssLogic : ConversionPairLogicBase
{
    public override string From => "krc";
    public override string To => "ass";
    public override FormatCategory Category => FormatCategory.Subtitle;
    public override string DisplayName => "KRC to ASS";
}
