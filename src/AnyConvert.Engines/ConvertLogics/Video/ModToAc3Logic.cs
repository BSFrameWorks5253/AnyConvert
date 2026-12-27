using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → AC3.</summary>
public sealed class ModToAc3Logic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "ac3";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to AC3";
}
