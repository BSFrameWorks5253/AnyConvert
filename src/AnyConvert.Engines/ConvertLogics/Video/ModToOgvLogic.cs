using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → OGV.</summary>
public sealed class ModToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to OGV";
}
