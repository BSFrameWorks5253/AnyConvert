using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → WEBA.</summary>
public sealed class Aup4ToWebaLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to WEBA";
}
