using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → STL.</summary>
public sealed class StepToStlLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to STL";
}
