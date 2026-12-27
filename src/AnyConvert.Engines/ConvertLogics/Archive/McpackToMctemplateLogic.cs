using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → Minecraft world template.</summary>
public sealed class McpackToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to Minecraft world template";
}
