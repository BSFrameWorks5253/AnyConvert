using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Speex → TTA.</summary>
public sealed class SpxToTtaLogic : ConversionPairLogicBase
{
    public override string From => "spx";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Speex to TTA";
}
