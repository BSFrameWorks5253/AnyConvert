using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → VOB.</summary>
public sealed class ModToVobLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "vob";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to VOB";
}
