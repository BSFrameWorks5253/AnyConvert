using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DMG → ISO.</summary>
public sealed class DmgToIsoLogic : ConversionPairLogicBase
{
    public override string From => "dmg";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DMG to ISO";
}
