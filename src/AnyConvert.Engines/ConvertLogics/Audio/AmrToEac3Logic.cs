using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → E-AC3.</summary>
public sealed class AmrToEac3Logic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "eac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to E-AC3";
}
