using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → WEBA.</summary>
public sealed class DtsToWebaLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to WEBA";
}
