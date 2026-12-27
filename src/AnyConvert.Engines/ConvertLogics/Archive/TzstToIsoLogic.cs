using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.ZST → ISO.</summary>
public sealed class TzstToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tzst";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.ZST to ISO";
}
