using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → CAF.</summary>
public sealed class OggToCafLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to CAF";
}
