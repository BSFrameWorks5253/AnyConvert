using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → M4B.</summary>
public sealed class Aup4ToM4bLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to M4B";
}
