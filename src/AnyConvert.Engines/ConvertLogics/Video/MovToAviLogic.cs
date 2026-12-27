using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AVI.</summary>
public sealed class MovToAviLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AVI";
}
