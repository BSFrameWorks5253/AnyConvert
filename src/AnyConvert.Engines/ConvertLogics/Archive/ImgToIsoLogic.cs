using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for IMG → ISO.</summary>
public sealed class ImgToIsoLogic : ConversionPairLogicBase
{
    public override string From => "img";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "IMG to ISO";
}
