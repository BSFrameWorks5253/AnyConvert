using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for IFF ILBM (Deluxe Paint) → JPEG 2000.</summary>
public sealed class IlbmToJp2Logic : ConversionPairLogicBase
{
    public override string From => "ilbm";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "IFF ILBM (Deluxe Paint) to JPEG 2000";
}
