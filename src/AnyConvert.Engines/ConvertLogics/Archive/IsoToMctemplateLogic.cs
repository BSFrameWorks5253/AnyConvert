using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ISO → Minecraft world template.</summary>
public sealed class IsoToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "iso";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ISO to Minecraft world template";
}
