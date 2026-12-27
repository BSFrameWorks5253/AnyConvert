using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → OGG.</summary>
public sealed class AuToOggLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to OGG";
}
