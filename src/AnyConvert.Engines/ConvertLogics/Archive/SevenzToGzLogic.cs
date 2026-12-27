using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → GZ.</summary>
public sealed class SevenzToGzLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to GZ";
}
