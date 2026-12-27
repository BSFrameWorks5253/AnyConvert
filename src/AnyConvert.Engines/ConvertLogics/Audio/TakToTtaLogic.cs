using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → TTA.</summary>
public sealed class TakToTtaLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to TTA";
}
