using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → M4A.</summary>
public sealed class ModToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to M4A";
}
