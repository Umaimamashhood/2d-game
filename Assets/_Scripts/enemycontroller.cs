using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class enemycontroller : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
     [SerializeField]
     private int  _enemyCount =5;
     [SerializeField]
     private Transform _spawnTopLeft,  _spawnTopRight, _spawnBottomLeft, _spawnBottomRight;
 
 // Start is called before the first frame update
    void Start()
    {
        for (int i=0; i< _enemyCount; i++)
        {
            SpawnEnemy();
        }
    }

    private void SpawnEnemy()
    {
        UnityEngine.Vector3 spawnPosition = SelectRandomPosition();
        GameObject enemyObject = Instantiate(_enemyPrefab, spawnPosition, UnityEngine.Quaternion.identity);
        enemy enemy = enemyObject.GetComponent<enemy>();
        if(enemy != null)
        {
            enemy.OnDie += SpawnEnemy;
        }
    }

    private UnityEngine.Vector3 SelectRandomPosition()
    {
        Transform selectedTransform= null;
        int randomValue = Random.Range(0,4);
        SpawnPointType spawnType = (SpawnPointType)randomValue;
        switch (spawnType)

        {
            case SpawnPointType.TopLeft:
                {
                    selectedTransform = _spawnTopLeft;
                    break;
                }

            case SpawnPointType.TopRight:
                {
                    selectedTransform = _spawnTopRight;
                    break;
                }

            case SpawnPointType.BottomLeft:
                {
                    selectedTransform = _spawnBottomLeft;
                    break;
                }

            case SpawnPointType.BottomRight:
                {
                    selectedTransform = _spawnBottomRight;
                    break;
                }
            default:
                {
                    selectedTransform = _spawnTopLeft;
                    break;
                }
        }

        return selectedTransform.position+ (UnityEngine.Vector3)Random.insideUnitCircle ;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public enum SpawnPointType
    {
        TopLeft,
        TopRight,
        BottomLeft,
        BottomRight
    }
}
