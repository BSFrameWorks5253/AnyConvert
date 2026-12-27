using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → WEBA.</summary>
public sealed class AmrToWebaLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to WEBA";
}
