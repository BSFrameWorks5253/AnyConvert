using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → Minecraft world template.</summary>
public sealed class CpioToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to Minecraft world template";
}
