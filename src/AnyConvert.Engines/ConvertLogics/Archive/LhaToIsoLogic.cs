using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → ISO.</summary>
public sealed class LhaToIsoLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to ISO";
}
