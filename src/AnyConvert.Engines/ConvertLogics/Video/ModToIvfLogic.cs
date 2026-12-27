using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → IVF.</summary>
public sealed class ModToIvfLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to IVF";
}
