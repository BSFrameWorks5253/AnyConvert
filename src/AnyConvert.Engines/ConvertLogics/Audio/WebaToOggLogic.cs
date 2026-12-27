using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → OGG.</summary>
public sealed class WebaToOggLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to OGG";
}
