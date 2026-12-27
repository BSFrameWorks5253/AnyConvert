using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.7Z → Minecraft world template.</summary>
public sealed class Tar7zToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "tar7z";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.7Z to Minecraft world template";
}
