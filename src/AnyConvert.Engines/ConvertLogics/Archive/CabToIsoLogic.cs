using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CAB → ISO.</summary>
public sealed class CabToIsoLogic : ConversionPairLogicBase
{
    public override string From => "cab";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CAB to ISO";
}
