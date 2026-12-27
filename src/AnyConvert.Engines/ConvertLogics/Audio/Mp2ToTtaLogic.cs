using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MP2 → TTA.</summary>
public sealed class Mp2ToTtaLogic : ConversionPairLogicBase
{
    public override string From => "mp2";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MP2 to TTA";
}
