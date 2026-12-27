using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → CAF.</summary>
public sealed class WebaToCafLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to CAF";
}
