using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Krita (KRA) → JPEG 2000.</summary>
public sealed class KraToJp2Logic : ConversionPairLogicBase
{
    public override string From => "kra";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Krita (KRA) to JPEG 2000";
}
