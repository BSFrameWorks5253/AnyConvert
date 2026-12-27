using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → ICO.</summary>
public sealed class HeicToIcoLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to ICO";
}
