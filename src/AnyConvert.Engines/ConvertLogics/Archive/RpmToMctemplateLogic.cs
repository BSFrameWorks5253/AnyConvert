using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → Minecraft world template.</summary>
public sealed class RpmToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to Minecraft world template";
}
