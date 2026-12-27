using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Minecraft world template.</summary>
public sealed class ZipToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Minecraft world template";
}
