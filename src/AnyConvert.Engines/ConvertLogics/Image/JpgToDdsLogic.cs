using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → DDS.</summary>
public sealed class JpgToDdsLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to DDS";
}
