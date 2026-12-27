using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → WMV.</summary>
public sealed class ModToWmvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to WMV";
}
