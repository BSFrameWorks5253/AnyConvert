using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → Minecraft world template.</summary>
public sealed class SevenzToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to Minecraft world template";
}
