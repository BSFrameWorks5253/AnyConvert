using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Z → GZ.</summary>
public sealed class ZToGzLogic : ConversionPairLogicBase
{
    public override string From => "z";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Z to GZ";
}
