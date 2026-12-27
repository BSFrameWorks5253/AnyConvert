using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → CAF.</summary>
public sealed class ApeToCafLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to CAF";
}
