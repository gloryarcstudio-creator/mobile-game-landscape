// Step U825 (Core/Passing): how much is there of a flier close to the camera. In the album's pictures all of it (AlbumView's lens has a nearer clip plane, .3, than the
// game's camera, .5, and that of a walk, .2). Its shadow is thrown whole: the caster knows nothing of this.
float4 _Passing;   // as a plane in the world
float4 _PassingSight;   // step U1005: the middle of the companion of a walk, and how wide the sight on them is; 0: no walk

float _Clear;           // so far before the companion it ends

// Core/Passing.Seen: what is on the line of sight to the companion is a ghost there
float Sighted(float3 at)
{
    if (_PassingSight.w <= 0) return 1;
    float3 to = _PassingSight.xyz - _WorldSpaceCameraPos, from = at - _WorldSpaceCameraPos;
    float way = max(length(to), .01), deep = dot(from, to / way), side = length(from - to / way * deep);
    return 1 - saturate((way - _Clear - deep) / .30) * .78 * (1 - smoothstep(.55, 1.6, side / _PassingSight.w));
}

float Kept(float3 at)
{
    if (abs(_ProjectionParams.y - .3) < .05) return 1;
    float k = saturate(dot(at, _Passing.xyz) + _Passing.w);
    return k * k * (3 - 2 * k) * Sighted(at);
}
