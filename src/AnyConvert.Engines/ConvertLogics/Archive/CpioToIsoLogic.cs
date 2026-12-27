using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CPIO → ISO.</summary>
public sealed class CpioToIsoLogic : ConversionPairLogicBase
{
    public override string From => "cpio";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CPIO to ISO";
}
