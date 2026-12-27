using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → AIFF.</summary>
public sealed class DsfToAiffLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to AIFF";
}
