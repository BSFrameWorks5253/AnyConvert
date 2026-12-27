using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for DEB → ISO.</summary>
public sealed class DebToIsoLogic : ConversionPairLogicBase
{
    public override string From => "deb";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "DEB to ISO";
}
