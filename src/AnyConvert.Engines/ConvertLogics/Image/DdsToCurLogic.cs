using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → CUR.</summary>
public sealed class DdsToCurLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to CUR";
}
