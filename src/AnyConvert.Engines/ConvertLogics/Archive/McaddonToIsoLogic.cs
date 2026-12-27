using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → ISO.</summary>
public sealed class McaddonToIsoLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to ISO";
}
