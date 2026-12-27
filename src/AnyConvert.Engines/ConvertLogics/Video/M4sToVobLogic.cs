using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → VOB.</summary>
public sealed class M4sToVobLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to VOB";
}
