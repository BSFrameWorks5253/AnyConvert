using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → E-AC3.</summary>
public sealed class Aup4ToEac3Logic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to E-AC3";
}
