using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → ISO.</summary>
public sealed class ArjToIsoLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to ISO";
}
