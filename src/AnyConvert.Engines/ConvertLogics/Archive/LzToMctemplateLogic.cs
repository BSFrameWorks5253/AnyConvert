using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → Minecraft world template.</summary>
public sealed class LzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to Minecraft world template";
}
