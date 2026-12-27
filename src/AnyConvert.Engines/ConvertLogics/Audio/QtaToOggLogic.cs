using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for QTA → OGG.</summary>
public sealed class QtaToOggLogic : ConversionPairLogicBase
{
    public override string From => "qta";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "QTA to OGG";
}
