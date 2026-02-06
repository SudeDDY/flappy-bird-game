using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _obstacle;

    [SerializeField]
    private float _yOffsetMin = 1f, _yOffsetMax = 4f;

    [SerializeField]
    private PlayerController _player;


    private float _spamFrequency = 3f;
    private float _timeNextSpawn = 0f;

    // Update is called once per frame
    void Update()
    {
        if (_timeNextSpawn <= 0f && _player.IsAlive)
        {
            Vector3 newPosition = new Vector3(transform.position.x, Random.Range(_yOffsetMin, _yOffsetMax));
            Instantiate(_obstacle, newPosition, transform.rotation);
            _timeNextSpawn = _spamFrequency;
        }
        else
        {
            _timeNextSpawn -= Time.deltaTime;
        }
    }
}
