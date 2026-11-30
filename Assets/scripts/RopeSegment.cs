using UnityEngine;

public class RopeSegment : MonoBehaviour
{
    Rope myRope;
    public void SetRope(Rope toSet)
    {
        myRope = toSet;
    }
    public Rope GetRope()
    {
        return myRope;
    }
}
