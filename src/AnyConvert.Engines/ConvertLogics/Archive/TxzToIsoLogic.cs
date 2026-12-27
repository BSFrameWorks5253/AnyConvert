using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.XZ → ISO.</summary>
public sealed class TxzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "txz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.XZ to ISO";
}
