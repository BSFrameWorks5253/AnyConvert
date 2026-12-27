using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → CAF.</summary>
public sealed class DffToCafLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to CAF";
}
