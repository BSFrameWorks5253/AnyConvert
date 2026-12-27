using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → TAR.GZ.</summary>
public sealed class MctemplateToTgzLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "tgz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to TAR.GZ";
}
