using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → OGG.</summary>
public sealed class NovToOggLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to OGG";
}
