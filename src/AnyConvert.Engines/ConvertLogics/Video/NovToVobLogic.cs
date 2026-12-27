using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → VOB.</summary>
public sealed class NovToVobLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to VOB";
}
