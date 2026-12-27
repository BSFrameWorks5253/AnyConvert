using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → DDS.</summary>
public sealed class PcdToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to DDS";
}
