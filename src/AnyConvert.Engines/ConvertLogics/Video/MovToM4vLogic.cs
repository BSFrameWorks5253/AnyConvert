using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → M4V.</summary>
public sealed class MovToM4vLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to M4V";
}
