using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZST → ISO.</summary>
public sealed class ZstToIsoLogic : ConversionPairLogicBase
{
    public override string From => "zst";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZST to ISO";
}
