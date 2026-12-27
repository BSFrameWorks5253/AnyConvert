using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → VOB.</summary>
public sealed class MovToVobLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to VOB";
}
