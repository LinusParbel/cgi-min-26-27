# Shared frustum consolidation

The user approved consolidating culling onto the professor's Engine.Frustum and pushing it. Keep game-specific animated bounds, camera/shadow filtering, spatial chunks and officer animation skipping. Octree adoption remains deferred until measured.

Approach: retain ViewFrustum as a compatibility adapter with no plane maths; make Engine.Frustum the single implementation. Preserve the existing box boundary tolerance, expressed against normalized plane normals. The sphere API remains unchanged.

1. Add direct Engine.Frustum boundary regression checks and observe failure with the current strict box test.
2. Move the tolerant box decision to Engine.Frustum and delegate ViewFrustum to it.
3. Run all rendering contracts and a Release build; review the diff for unchanged animation/shadow decisions.
4. Commit only this change and push feature/photo-to-model.

Review focus: all six clip planes, small boundary offsets, clearly outside bounds, perspective and orthographic callers, existing offscreen shadow and officer bounds contracts. No performance improvement is claimed.
