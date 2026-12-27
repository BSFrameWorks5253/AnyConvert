using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → DDS.</summary>
public sealed class CurToDdsLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to DDS";
}
