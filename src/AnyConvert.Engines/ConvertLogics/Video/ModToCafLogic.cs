using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → CAF.</summary>
public sealed class ModToCafLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "caf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to CAF";
}
