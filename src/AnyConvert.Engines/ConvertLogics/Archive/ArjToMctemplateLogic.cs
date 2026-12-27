using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → Minecraft world template.</summary>
public sealed class ArjToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to Minecraft world template";
}
