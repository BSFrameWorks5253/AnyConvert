using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → CAF.</summary>
public sealed class DsfToCafLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to CAF";
}
