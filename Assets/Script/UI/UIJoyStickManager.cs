using UnityEngine;

public class UIJoyStickManager : MonoBehaviour
{
    public CommonJoyStick ComJoyStick;
    public Vector2 Direction => (ComJoyStick.Dir);
    
    
}
