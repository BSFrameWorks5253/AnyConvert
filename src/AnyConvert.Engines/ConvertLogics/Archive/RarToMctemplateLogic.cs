using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → Minecraft world template.</summary>
public sealed class RarToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to Minecraft world template";
}
