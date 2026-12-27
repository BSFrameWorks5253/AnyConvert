using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → AU.</summary>
public sealed class DsfToAuLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "au";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to AU";
}
