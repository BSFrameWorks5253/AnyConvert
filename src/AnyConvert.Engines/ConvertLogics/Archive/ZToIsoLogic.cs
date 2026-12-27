using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → ISO.</summary>
public sealed class ZToIsoLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to ISO";
}
