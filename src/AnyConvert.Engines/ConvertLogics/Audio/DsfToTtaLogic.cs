using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → TTA.</summary>
public sealed class DsfToTtaLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to TTA";
}
