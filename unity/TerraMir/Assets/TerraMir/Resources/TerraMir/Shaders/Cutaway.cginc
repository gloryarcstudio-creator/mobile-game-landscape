// Step U1187 (Core/Rooms, Runtime/Indoors): a house with its roof off. What of it is cut away, told by where a point lies in the house's own frame: over the room everything, in the belt of a wall what is higher
// than that wall is cut just now, and what stands outside of the walls, the eaves and the porch, down to a hand over the floor. Set on a material of its own; without that the whole house stands.
float4 _CutAt;      // xyz: the middle of the room on its floor (world); w: 0 nothing is cut, 1 the house, 2 what is in the room: one height for all of it
float4 _CutWay;     // from the middle to the right wall (x, z), to the front wall (x, z)
float4 _CutHalf;    // half the width and the depth to the outer faces, how thick the walls are, how high what stands outside stays
float4 _CutHigh;    // how high the walls stay over the floor: right, left, front, back
float4 _CutRoof;    // x: how high the cut over the room is just now: it comes down from above the roof; y: how far the ends of the logs stick out at a corner; z: how high the boxes and shutters on a wall stay
// Step U1189: a round hut (Core/Hutroom) has ten walls, each with a height of its own: _CutHigh, _CutRing, _CutRing2.xy, from the door to the right. _CutAt.w: 3 the house, whose _CutHalf holds how far
// from the middle its walls begin and end, 4 what stands at the walls inside
float4 _CutRing, _CutRing2;
// Step U1190: what stands before the house beyond the eaves and farther to the left than x is left alone (the bench of the school); 0: all of it is cut; y: so far before the house everything is left alone (the yard of the inn)
float4 _CutYard;
float Cutaway(float3 at)
{
    float3 to = at - _CutAt.xyz; if (_CutAt.w > 1.5 && _CutAt.w < 2.5) return _CutHigh.x - to.y;
    // step U1195: a tower with two rooms one over the other (Core/Lightroom): a plane goes through it, before that so much stays of the wall
    // step U1216: _CutHalf.y: only so far from its middle (the great windmill has a store beside it); 0: everywhere
    if (_CutAt.w > 4.5 && _CutHalf.y > .01 && length(to.xz) > _CutHalf.y) return 1e4 - to.y;
    if (_CutAt.w > 4.5) return (dot(to.xz, _CutWay.zw) > _CutHalf.x ? _CutHigh.x : 1e4) - to.y;
    if (_CutAt.w > 2.5)
    {
        float2 q = float2(dot(to.xz, _CutWay.xy), dot(to.xz, _CutWay.zw)); float turn = frac(atan2(q.x, q.y) / 6.2831853 + 1.0) * 10.0, k = min(floor(turn), 9.0), away = length(q) * cos((turn - k - .5) * .6283185);
        float side = dot(step(abs(k - float4(0, 1, 2, 3)), .5), _CutHigh) + dot(step(abs(k - float4(4, 5, 6, 7)), .5), _CutRing) + dot(step(abs(k - float2(8, 9)), .5), _CutRing2.xy); if (_CutAt.w > 3.5) return side - to.y;
        return (away < _CutHalf.x ? _CutRoof.x : away < _CutHalf.y ? side : away < _CutHalf.y + .11 ? min(_CutRoof.z, side) : _CutHalf.w) - to.y;
    }
    float2 p = float2(dot(to.xz, _CutWay.xy), dot(to.xz, _CutWay.zw)), off = abs(p) - _CutHalf.xy, belt = step(-_CutHalf.zz, off);
    float wall = max(belt.x * (p.x > 0 ? _CutHigh.x : _CutHigh.y), belt.y * (p.y > 0 ? _CutHigh.z : _CutHigh.w)), beside = max(off.x, off.y), corner = min(off.x, off.y);
    float high = belt.x + belt.y < .5 ? _CutRoof.x : _CutYard.z > .01 && off.y > _CutYard.z && p.y > 0 ? (off.y > .09 ? 1e4 : .150) : beside < _CutRoof.y && (beside < .045 || corner > -_CutHalf.z) ? wall : beside < .17 ? min(_CutRoof.z, wall) : _CutYard.x < -.01 && off.y > .26 && p.x < _CutYard.x || _CutYard.y > .01 && off.y > _CutYard.y && p.y > 0 ? 1e4 : _CutHalf.w;
    return high - to.y;
}
