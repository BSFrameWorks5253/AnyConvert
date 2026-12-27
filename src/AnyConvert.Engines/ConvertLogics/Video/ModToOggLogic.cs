using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → OGG.</summary>
public sealed class ModToOggLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to OGG";
}
