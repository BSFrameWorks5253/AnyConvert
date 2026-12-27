using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → VOB.</summary>
public sealed class RmToVobLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to VOB";
}
