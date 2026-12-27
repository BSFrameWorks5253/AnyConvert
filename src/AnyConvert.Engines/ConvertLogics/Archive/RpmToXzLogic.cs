using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → XZ.</summary>
public sealed class RpmToXzLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to XZ";
}
