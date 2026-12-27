using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOD → MXF.</summary>
public sealed class ModToMxfLogic : ConversionPairLogicBase
{
    public override string From => "mod";
    public override string To => "mxf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOD to MXF";
}
