using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → Minecraft world template.</summary>
public sealed class LhaToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to Minecraft world template";
}
