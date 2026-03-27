using UnityEngine;

public class CubeSplitter : MonoBehaviour
{
    [SerializeField] private float _chanceMultiplier = 0.5f;
    [SerializeField] private float _scaleMultiplier = 0.5f;

    [SerializeField] private int _minSpawnCount = 2;
    [SerializeField] private int _maxSpawnCount = 6;

    public void Split(CubeData parentData)
    {
        if (Random.value <= (float)parentData.SplitChance)
        {
            SpawnCubes(parentData);
        }
        else
        {
            if (parentData.TryGetComponent(out Exploder exploder))
            {
                exploder.Explode();
            }
        }

        Destroy(parentData.gameObject);
    }

    private void SpawnCubes(CubeData parentData)
    {
        int count = Random.Range(_minSpawnCount, _maxSpawnCount + 1);

        for (int i = 0; i < count; i++)
        {
            GameObject newCube = Instantiate(parentData.gameObject);

            if (newCube.TryGetComponent(out CubeData newData))
            {
                newData.Initialize(parentData.SplitChance * _chanceMultiplier, parentData.SplitLevel + 1);
            }

            newCube.transform.localScale = parentData.transform.localScale * _scaleMultiplier;

            if (newCube.TryGetComponent(out ColorHandler colorHandler))
            {
                colorHandler.ChangeToRandomColor();
            }
        }
    }
}