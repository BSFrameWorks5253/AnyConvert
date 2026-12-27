using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MXF → MKA.</summary>
public sealed class MxfToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mxf";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MXF to MKA";
}
