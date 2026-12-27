using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → TAR.XZ.</summary>
public sealed class MctemplateToTxzLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "txz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to TAR.XZ";
}
