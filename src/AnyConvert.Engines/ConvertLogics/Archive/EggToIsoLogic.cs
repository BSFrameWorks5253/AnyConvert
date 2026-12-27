using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for EGG → ISO.</summary>
public sealed class EggToIsoLogic : ConversionPairLogicBase
{
    public override string From => "egg";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "EGG to ISO";
}
