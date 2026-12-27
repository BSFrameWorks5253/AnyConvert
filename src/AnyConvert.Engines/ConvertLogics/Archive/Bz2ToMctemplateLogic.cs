using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for BZ2 → Minecraft world template.</summary>
public sealed class Bz2ToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "bz2";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "BZ2 to Minecraft world template";
}
