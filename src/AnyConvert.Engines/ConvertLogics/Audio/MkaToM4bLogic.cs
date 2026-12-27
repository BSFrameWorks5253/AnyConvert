using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → M4B.</summary>
public sealed class MkaToM4bLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to M4B";
}
