using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Valve pak (VPK) → ISO.</summary>
public sealed class VpkToIsoLogic : ConversionPairLogicBase
{
    public override string From => "vpk";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Valve pak (VPK) to ISO";
}
