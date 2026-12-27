using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for M4R → CAF.</summary>
public sealed class M4rToCafLogic : ConversionPairLogicBase
{
    public override string From => "m4r";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "M4R to CAF";
}
