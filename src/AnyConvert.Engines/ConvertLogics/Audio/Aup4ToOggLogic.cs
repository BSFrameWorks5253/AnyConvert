using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Audacity project → OGG.</summary>
public sealed class Aup4ToOggLogic : ConversionPairLogicBase
{
    public override string From => "aup4";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Audacity project to OGG";
}
