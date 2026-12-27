using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZXP (Adobe extension) → ISO.</summary>
public sealed class ZxpToIsoLogic : ConversionPairLogicBase
{
    public override string From => "zxp";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZXP (Adobe extension) to ISO";
}
