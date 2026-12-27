using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for TTA → OGG.</summary>
public sealed class TtaToOggLogic : ConversionPairLogicBase
{
    public override string From => "tta";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "TTA to OGG";
}
