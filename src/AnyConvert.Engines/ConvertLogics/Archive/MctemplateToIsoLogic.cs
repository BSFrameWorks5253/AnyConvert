using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → ISO.</summary>
public sealed class MctemplateToIsoLogic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to ISO";
}
