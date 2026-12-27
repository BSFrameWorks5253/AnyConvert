using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → M4R.</summary>
public sealed class ModToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to M4R";
}
