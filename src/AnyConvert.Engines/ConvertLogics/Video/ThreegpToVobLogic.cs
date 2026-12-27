using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → VOB.</summary>
public sealed class ThreegpToVobLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to VOB";
}
