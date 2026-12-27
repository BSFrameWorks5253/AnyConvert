using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → TTA.</summary>
public sealed class AmrToTtaLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to TTA";
}
