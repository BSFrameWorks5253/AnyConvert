using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → VOB.</summary>
public sealed class IvfToVobLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to VOB";
}
