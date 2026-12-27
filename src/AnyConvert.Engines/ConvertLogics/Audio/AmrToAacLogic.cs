using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → AAC.</summary>
public sealed class AmrToAacLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to AAC";
}
