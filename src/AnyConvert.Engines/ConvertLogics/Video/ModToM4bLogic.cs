using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → M4B.</summary>
public sealed class ModToM4bLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to M4B";
}
