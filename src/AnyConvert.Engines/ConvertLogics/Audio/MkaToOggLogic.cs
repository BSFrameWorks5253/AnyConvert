using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for MKA → OGG.</summary>
public sealed class MkaToOggLogic : ConversionPairLogicBase
{
    public override string From => "mka";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "MKA to OGG";
}
