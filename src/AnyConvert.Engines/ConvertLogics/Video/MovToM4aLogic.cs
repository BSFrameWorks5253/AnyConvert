using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → M4A.</summary>
public sealed class MovToM4aLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "m4a";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to M4A";
}
