using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → Minecraft world template.</summary>
public sealed class DebToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to Minecraft world template";
}
