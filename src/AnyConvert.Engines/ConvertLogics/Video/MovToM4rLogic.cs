using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → M4R.</summary>
public sealed class MovToM4rLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to M4R";
}
