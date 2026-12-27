using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → AU.</summary>
public sealed class Aup4ToAuLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to AU";
}
