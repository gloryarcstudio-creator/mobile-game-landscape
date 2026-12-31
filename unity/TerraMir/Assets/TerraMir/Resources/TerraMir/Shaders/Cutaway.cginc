// Step U1187 (Core/Rooms, Runtime/Indoors): a house with its roof off. What of it is cut away, told by where a point lies in the house's own frame: over the room everything, in the belt of a wall what is higher
// than that wall is cut just now, and what stands outside of the walls, the eaves and the porch, down to a hand over the floor. Set on a material of its own; without that the whole house stands.
float4 _CutAt;      // xyz: the middle of the room on its floor (world); w: 0 nothing is cut, 1 the house, 2 what is in the room: one height for all of it
float4 _CutWay;     // from the middle to the right wall (x, z), to the front wall (x, z)
float4 _CutHalf;    // half the width and the depth to the outer faces, how thick the walls are, how high what stands outside stays
float4 _CutHigh;    // how high the walls stay over the floor: right, left, front, back
float4 _CutRoof;    // x: how high the cut over the room is just now: it comes down from above the roof; y: how far the ends of the logs stick out at a corner; z: how high the boxes and shutters on a wall stay
float Cutaway(float3 at)
{
    float3 to = at - _CutAt.xyz; if (_CutAt.w > 1.5) return _CutHigh.x - to.y;
    float2 p = float2(dot(to.xz, _CutWay.xy), dot(to.xz, _CutWay.zw)), off = abs(p) - _CutHalf.xy, belt = step(-_CutHalf.zz, off);
    float wall = max(belt.x * (p.x > 0 ? _CutHigh.x : _CutHigh.y), belt.y * (p.y > 0 ? _CutHigh.z : _CutHigh.w)), beside = max(off.x, off.y), corner = min(off.x, off.y);
    float high = belt.x + belt.y < .5 ? _CutRoof.x : beside < _CutRoof.y && (beside < .045 || corner > -_CutHalf.z) ? wall : beside < .17 ? min(_CutRoof.z, wall) : _CutHalf.w;
    return high - to.y;
}
