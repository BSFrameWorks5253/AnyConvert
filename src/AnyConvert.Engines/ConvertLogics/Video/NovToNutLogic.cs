using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → NUT.</summary>
public sealed class NovToNutLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to NUT";
}
