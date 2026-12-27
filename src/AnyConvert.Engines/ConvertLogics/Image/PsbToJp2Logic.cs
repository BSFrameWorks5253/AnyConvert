using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → JPEG 2000.</summary>
public sealed class PsbToJp2Logic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to JPEG 2000";
}
