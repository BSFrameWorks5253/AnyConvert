using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → ISO.</summary>
public sealed class RarToIsoLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to ISO";
}
