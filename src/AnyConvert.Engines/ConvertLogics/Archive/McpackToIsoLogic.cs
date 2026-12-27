using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft pack → ISO.</summary>
public sealed class McpackToIsoLogic : ConversionPairLogicBase
{
    public override string From => "mcpack";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft pack to ISO";
}
