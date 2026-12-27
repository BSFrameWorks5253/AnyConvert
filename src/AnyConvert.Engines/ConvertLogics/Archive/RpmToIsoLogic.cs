using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → ISO.</summary>
public sealed class RpmToIsoLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to ISO";
}
