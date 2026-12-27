using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → SGI.</summary>
public sealed class HeicToSgiLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to SGI";
}
