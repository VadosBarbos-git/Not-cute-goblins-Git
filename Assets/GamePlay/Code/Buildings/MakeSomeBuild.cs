
using UnityEngine;

class MakeSomeBuild : MonoBehaviour
{
    public int PointsToMake;

    private int curentPoint = 0;
    public GameObject Build;
    private bool end = false;
    public void MakeBuild()
    {
        curentPoint++;
        if (curentPoint >= PointsToMake && !end)
        {
            end = true;
            endBuild();
        }
    }
    private void endBuild()
    {
        Instantiate(Build, transform.position, Quaternion.identity);
        Destroy(this);
    }


}

