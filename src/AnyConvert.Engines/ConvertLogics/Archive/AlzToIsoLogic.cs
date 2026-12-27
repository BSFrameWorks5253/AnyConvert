using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ALZ → ISO.</summary>
public sealed class AlzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "alz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ALZ to ISO";
}
