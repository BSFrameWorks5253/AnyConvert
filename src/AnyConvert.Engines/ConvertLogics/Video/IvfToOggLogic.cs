using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → OGG.</summary>
public sealed class IvfToOggLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to OGG";
}
