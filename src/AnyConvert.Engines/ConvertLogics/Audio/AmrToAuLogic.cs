using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → AU.</summary>
public sealed class AmrToAuLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to AU";
}
