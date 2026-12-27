using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Source map (BSP) → ISO.</summary>
public sealed class BspToIsoLogic : ConversionPairLogicBase
{
    public override string From => "bsp";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Source map (BSP) to ISO";
}
