using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → OGG.</summary>
public sealed class ThreegpToOggLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to OGG";
}
