// Step U909, for the trees of the headland too since step U941: what stands between the camera of a walk and whoever it goes with is sifted out by dots.
#ifndef TERRAMIR_BESIDE
#define TERRAMIR_BESIDE
float4 _LeafSight;   // CameraRig: whom a walk goes with (world) and how far round them nothing hides them; w 0: no walk

// which of sixteen dots of the picture this one is, over 0 up to 1: what is kept by less than that is left out (their order as in PersonPassing)
float Dots(float3 at)
{
    float4 c = UnityWorldToClipPos(at); float2 dot4 = fmod(floor((c.xy / c.w * .5 + .5) * _ScreenParams.xy), 4.), two = fmod(dot4, 2.), one = floor(dot4 * .5);
    return (4. * (two.x * 2. + two.y * 3. - 4. * two.x * two.y) + (one.x * 2. + one.y * 3. - 4. * one.x * one.y) + 1.) / 17.;
}

// step U909: 0 on the way from the camera to whoever a walk goes with, 1 beside it, by dots between
float Aside(float3 at)
{
    float3 way = _LeafSight.xyz - _WorldSpaceCameraPos, to = at - _WorldSpaceCameraPos; float part = dot(to, way) / max(.01, dot(way, way)), off = length(to - way * part) / _LeafSight.w;
    float kept = max(smoothstep(.75, 1.25, off / max(.3, min(1, part))), smoothstep(-.36, -.10, (part - 1.) * length(way) / _LeafSight.w));
    // step U1141: in a thicket of firs the boughs hung right before the lens, as wide as the picture, and were a blue haze of dots over all of it. What is nearer than an arm goes, whichever side it is on
    return kept * smoothstep(.30, .85, length(to));
}
float Beside(float3 at) { return Aside(at) - Dots(at); }
// step U1225: no bough of a tree beside the house hangs into a room that is looked into (Indoors): the room's middle (x, z), half its width and depth; the way to its right wall (x, z), how far it is open
float4 _RoomSight, _RoomSide;
float Roomy(float3 at)
{
    float2 to = at.xz - _RoomSight.xy, off = abs(float2(dot(to, _RoomSide.xy), dot(to, float2(-_RoomSide.y, _RoomSide.x)))) - _RoomSight.zw;
    return lerp(1, smoothstep(-.03, .05, max(off.x, off.y)), _RoomSide.z);
}

// step U1091: the post (Core/Posts) that the camera of a walk glides past: where it stands (x, z), how far round it all goes with it (its flag, its pot), how much of it is gone. Not the ground it stands on
float4 _PostSight;
float Gone(float3 at, float up) { return max(1. - _PostSight.w * (1. - smoothstep(_PostSight.z * .85, _PostSight.z, length(at.xz - _PostSight.xy))), smoothstep(.75, .9, abs(up))) - Dots(at); }

// step U1251: a place under an awning that is looked at from near by (Runtime/YardPanel): what hangs there, from one corner to the other, is drawn aside by dots, its edge stays; w of the first: how much of it is gone
float4 _AwningLow, _AwningHigh;
float Awning(float3 at) { float3 into = min(at - _AwningLow.xyz, _AwningHigh.xyz - at); return 1. - _AwningLow.w * smoothstep(0., .06, min(into.x, min(into.y, into.z))) - Dots(at); }
// what belongs to that place itself: no dots on its tables
float Laid(float3 at) { float3 into = min(at - _AwningLow.xyz, _AwningHigh.xyz - at); return step(-.45, min(into.x, into.z)) * step(.5, _AwningLow.w); }
#endif
