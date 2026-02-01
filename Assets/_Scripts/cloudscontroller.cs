using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class cloudscontroller : MonoBehaviour

{
    [SerializeField]
    private Transform[] _clouds= new Transform[6];
     [SerializeField]
     private float _speed = 1.0f;
     [SerializeField]
     private float _xlimit = 12.5f;
    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        for (int i=0; i < _clouds.Length; i++)
        {
            _clouds[i].position=_clouds[i].position + UnityEngine.Vector3.right*Time.deltaTime*_speed;
        
        if (_clouds[i].position.x> _xlimit)
        {
            _clouds[i].position -= new UnityEngine.Vector3(2*_xlimit,0,0 );
        }
        }
    }
}
