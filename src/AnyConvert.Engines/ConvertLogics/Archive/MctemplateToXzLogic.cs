using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → XZ.</summary>
public sealed class MctemplateToXzLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to XZ";
}
