using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → PNG.</summary>
public sealed class DdsToPngLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to PNG";
}
