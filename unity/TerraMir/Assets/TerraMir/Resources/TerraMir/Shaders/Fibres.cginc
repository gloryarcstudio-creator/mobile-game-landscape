// Step U1141: wood from close by. The picture of the planks was painted for houses as large as a thumb, and the settlers' houses have none at all: a step from the wall their paint was a sheet of plastic. There one sees
// the fibres run along the board, dark lines where the paint has sunk in, lighter and darker lengths. From the usual height nothing of this is reached.
#ifndef TERRAMIR_FIBRES
#define TERRAMIR_FIBRES
#include "Luck.cginc"
float _GroundFine;
float Weft(float2 p) { float2 c = floor(p), f = p - c; f = f * f * (3 - 2 * f); return lerp(lerp(Luck(c).x, Luck(c + float2(1, 0)).x, f.x), lerp(Luck(c + float2(0, 1)).x, Luck(c + float2(1, 1)).x, f.x), f.y); }
// how light it is there, about 1; uv: along the grain and across it, in tiles of the picture of the boards (Core/Planks); strength: .3 under paint, .6 bare wood, 0 none
float Fibres(float2 uv, float strength)
{
    float2 dx = ddx(uv), dy = ddy(uv); float wide = max(abs(dx.y), abs(dy.y)), light = 1, near = strength < .01 ? 0 : _GroundFine * (1 - smoothstep(.0045, .0110, wide));
    UNITY_BRANCH if (near > .004)
    {
        float2 q = uv * float2(5.5, 74); q.y += (Weft(uv * float2(3.1, 9)) - .5) * 5.2; float vein = Weft(q), hair = Weft(uv * float2(19, 210) + 31);
        light = 1 + ((vein - .5) * .34 + (hair - .5) * .20 * (1 - smoothstep(.0015, .0040, wide)) - .30 * smoothstep(.80, .97, vein)) * (.45 + .55 * strength) * near;
    }
    return light;
}
// step U1146: a thing that wears no picture of the boards besides (Core/Carpentry): the broad veins of that picture, too, which one sees from further off
float Boards(float2 uv, float strength)
{
    float light = Fibres(uv, strength), wide = max(abs(ddx(uv.y)), abs(ddy(uv.y))), near = strength < .01 ? 0 : _GroundFine * (1 - smoothstep(.014, .034, wide));
    UNITY_BRANCH if (near > .004) { float2 q = uv * float2(1.7, 21) + 7; q.y += (Weft(uv * float2(1.3, 4)) - .5) * 3.4; float vein = Weft(q); light *= 1 + ((vein - .5) * .52 - .22 * smoothstep(.72, .92, vein)) * (.40 + strength) * near; }
    return light;
}
// the same for a model's skin: hide and away as Timbered leaves them, from the place, the normal and the mark of a corner
void Timbered(float4 mark, inout float3 hide, inout float3 away)
{
    if (mark.z > 1.5) { float3 p = hide, n = away; hide = (mark.z < 3 ? p : mark.z < 4 ? p.yxz : p.zyx) * mark.y + mark.x; away = 2 * (mark.z < 3 ? n : mark.z < 4 ? n.yxz : n.zyx); }      // turned wood: the way of its fibres comes first
    else if (mark.z > .01) { hide = mark.xyz; away = 0; }
}
float Timber(float3 hide, float3 away)
{
    float long_ = dot(away, away); float3 n = abs(away); float2 side = n.y >= n.x && n.y >= n.z ? hide.xz : n.z >= n.x ? hide.xy : hide.yz;
    return Boards(long_ > 2.2 ? side : hide.xy, long_ > 2.2 ? .6 : long_ < .2 ? hide.z : 0);
}
#endif
