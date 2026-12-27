using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → Minecraft world template.</summary>
public sealed class XzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to Minecraft world template";
}
