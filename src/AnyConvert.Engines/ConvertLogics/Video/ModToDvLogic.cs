using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → DV.</summary>
public sealed class ModToDvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to DV";
}
