using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TAK → CAF.</summary>
public sealed class TakToCafLogic : ConversionPairLogicBase
{
    public override string From => "tak";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TAK to CAF";
}
