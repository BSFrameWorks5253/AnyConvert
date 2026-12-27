using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → TTA.</summary>
public sealed class M4rToTtaLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to TTA";
}
