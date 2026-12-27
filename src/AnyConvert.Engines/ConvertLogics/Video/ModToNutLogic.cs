using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → NUT.</summary>
public sealed class ModToNutLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to NUT";
}
