using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world → ISO.</summary>
public sealed class McworldToIsoLogic : ConversionPairLogicBase
{
    public override string From => "mcworld";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world to ISO";
}
