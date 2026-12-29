// throw=1 (step U1081): lumps of earth, torn grass, drops and splinters fly up all the time round the place the camera looks at (Core/Scatter)
using TerraMir; using TerraMir.Core; using UnityEngine;
sealed class Throw : MonoBehaviour
{
    static LandView view; float next;
    public static void Begin(LandView v) { view = v; v.gameObject.AddComponent<Throw>(); }
    void Update()
    {
        if (view.Clods == null || (next -= Time.deltaTime) > 0) return; next = .12f; double x = view.Tables.CamX, z = view.Tables.CamZ, y = view.Land.StandY(x, z) + .10; double X(double o) => x + o + TerraMath.Wdx(x + o, z); double Z(double o) => z + TerraMath.Wdz(x + o, z);
        view.Clods.Puff(X(-.45), y, Z(-.45)); view.Clods.Grass(X(-.15), y, Z(-.15)); for (int k = 0; k < 3; k++) { double a = Random.value * 6.28; view.Clods.Bit(X(.45), y, Z(.45), System.Math.Cos(a) * .3, 1.1, System.Math.Sin(a) * .3, .7, .35, 0xd9b98a); view.Clods.Bit(X(.15), y, Z(.15), System.Math.Cos(a) * .4, 1.3, System.Math.Sin(a) * .4, .7, .6, Clods.CLOD_COLS[k]); }
    }
}
