using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Modrinth modpack → ISO.</summary>
public sealed class MrpackToIsoLogic : ConversionPairLogicBase
{
    public override string From => "mrpack";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Modrinth modpack to ISO";
}
