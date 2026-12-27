using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → ISO.</summary>
public sealed class SevenzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to ISO";
}
