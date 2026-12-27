using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for GLB → PLY.</summary>
public sealed class GlbToPlyLogic : ConversionPairLogicBase
{
    public override string From => "glb";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "GLB to PLY";
}
