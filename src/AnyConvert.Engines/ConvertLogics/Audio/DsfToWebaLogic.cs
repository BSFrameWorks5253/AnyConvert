using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DSF → WEBA.</summary>
public sealed class DsfToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dsf";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DSF to WEBA";
}
