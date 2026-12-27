using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → M4A.</summary>
public sealed class Aup4ToM4aLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to M4A";
}
