using UnityEngine;

public class SimpleCarController : MonoBehaviour
{
    public float speed = 10f;
    public float turnspeed = 300f;
    private void Update()
    {
        float move =Input.GetAxis("Vertical")*speed*Time.deltaTime;
        float turn =Input.GetAxis("Horizontal")*turnspeed*Time.deltaTime;
        transform.Translate(0, 0, move);
        transform.Rotate(0, turn, 0);

    }



}
