using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → Minecraft world template.</summary>
public sealed class TxzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to Minecraft world template";
}
