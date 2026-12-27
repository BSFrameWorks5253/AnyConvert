using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → CAF.</summary>
public sealed class AmrToCafLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to CAF";
}
