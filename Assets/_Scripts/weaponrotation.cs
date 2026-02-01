using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class weaponrotation : MonoBehaviour
{
    [SerializeField]
    private Rigidbody2D _rb2D ;
    [SerializeField]
    private float _speed =200;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        _rb2D.MoveRotation(_rb2D.rotation + _speed* Time.fixedDeltaTime);
        
    }
}
