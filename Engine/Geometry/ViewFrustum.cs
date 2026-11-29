using OpenTK.Mathematics;

namespace Engine.Geometry;

/// <summary>Compatibility adapter over the shared engine frustum for bounds-based callers.</summary>
public readonly struct ViewFrustum
{
    readonly Frustum frustum;

    public ViewFrustum(Matrix4 viewProjection)
    {
        frustum = new Frustum(viewProjection);
    }

    // A default adapter has no clipping planes and conservatively accepts everything.
    public bool Intersects(Bounds3 bounds) => frustum is null || frustum.BoxInFrustum(bounds.Min, bounds.Max);
}
