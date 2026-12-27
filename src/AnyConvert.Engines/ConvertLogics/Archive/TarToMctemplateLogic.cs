using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → Minecraft world template.</summary>
public sealed class TarToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to Minecraft world template";
}
