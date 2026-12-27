using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → FLV.</summary>
public sealed class ModToFlvLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "flv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to FLV";
}
