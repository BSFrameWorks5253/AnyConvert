using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → JPEG 2000.</summary>
public sealed class MiffToJp2Logic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to JPEG 2000";
}
