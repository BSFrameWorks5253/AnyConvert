using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → JPEG 2000.</summary>
public sealed class PfmToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to JPEG 2000";
}
