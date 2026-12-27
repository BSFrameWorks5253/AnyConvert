using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Live Photo (LIVP) → JPEG 2000.</summary>
public sealed class LivpToJp2Logic : ConversionPairLogicBase
{
    public override string From => "livp";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Live Photo (LIVP) to JPEG 2000";
}
