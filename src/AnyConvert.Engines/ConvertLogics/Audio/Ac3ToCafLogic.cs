using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → CAF.</summary>
public sealed class Ac3ToCafLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to CAF";
}
