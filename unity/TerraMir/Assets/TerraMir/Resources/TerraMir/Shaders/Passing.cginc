// Step U825 (Core/Passing): how much is there of a flier close to the camera. In the album's pictures all of it (AlbumView's lens has a nearer clip plane, .3, than the
// game's camera, .5, and that of a walk, .2). Its shadow is thrown whole: the caster knows nothing of this.
float4 _Passing;   // as a plane in the world

float Kept(float3 at)
{
    float k = abs(_ProjectionParams.y - .3) < .05 ? 1 : saturate(dot(at, _Passing.xyz) + _Passing.w);
    return k * k * (3 - 2 * k);
}
