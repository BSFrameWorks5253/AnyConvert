using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → TAR.</summary>
public sealed class MctemplateToTarLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "tar";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to TAR";
}
