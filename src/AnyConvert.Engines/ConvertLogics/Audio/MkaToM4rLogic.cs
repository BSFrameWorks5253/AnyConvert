using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → M4R.</summary>
public sealed class MkaToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to M4R";
}
