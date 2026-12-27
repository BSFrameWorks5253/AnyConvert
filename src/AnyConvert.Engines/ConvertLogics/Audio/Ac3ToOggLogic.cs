using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AC3 → OGG.</summary>
public sealed class Ac3ToOggLogic : ConversionPairLogicBase
{
    public override string From => "ac3";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AC3 to OGG";
}
