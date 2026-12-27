using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for XZ → ISO.</summary>
public sealed class XzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "xz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "XZ to ISO";
}
