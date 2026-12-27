using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.GZ → ISO.</summary>
public sealed class TgzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tgz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.GZ to ISO";
}
