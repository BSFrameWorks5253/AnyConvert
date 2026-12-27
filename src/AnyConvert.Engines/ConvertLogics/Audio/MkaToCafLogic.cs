using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → CAF.</summary>
public sealed class MkaToCafLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to CAF";
}
