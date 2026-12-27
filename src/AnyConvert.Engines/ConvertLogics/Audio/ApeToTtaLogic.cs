using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → TTA.</summary>
public sealed class ApeToTtaLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to TTA";
}
