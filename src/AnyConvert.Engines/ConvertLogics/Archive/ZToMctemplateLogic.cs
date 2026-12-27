using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → Minecraft world template.</summary>
public sealed class ZToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to Minecraft world template";
}
