using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for E-AC3 → WEBA.</summary>
public sealed class Eac3ToWebaLogic : ConversionPairLogicBase
{
    public override string From => "eac3";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "E-AC3 to WEBA";
}
