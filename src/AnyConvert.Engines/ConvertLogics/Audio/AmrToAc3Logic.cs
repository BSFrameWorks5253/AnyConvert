using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → AC3.</summary>
public sealed class AmrToAc3Logic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to AC3";
}
