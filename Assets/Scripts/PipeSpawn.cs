using System.Collections.Generic;
using UnityEngine;

public class PipeSpawn : MonoBehaviour
{
    [SerializeField] private GameObject pipePrefab;
    [SerializeField] private float spawnRate = 60f;
    [SerializeField] private float heightOffset = 0.8f;
    [SerializeField] private int poolSize = 10;

    private float timer;

    private Camera mainCamera;

    private Queue<PipeController> pipePool = new Queue<PipeController>();

    private List<PipeController> allPipes = new List<PipeController>();

    private void Awake()
    {

        mainCamera = Camera.main;
        SetSpawnPosition();
        CreatePool();

    }

    private void Update()
    {
        if (GameManager.Instance.GameState != GameState.Playing) return;

        timer += Time.deltaTime;

        while (timer > spawnRate)
        {
            timer -= spawnRate;
            SpawnPipe();
        }
    }

    private void SetSpawnPosition()
    {
        float screenRight = mainCamera.orthographicSize * mainCamera.aspect;

        float spawnX = screenRight + 0.5f;
        Vector3 pos = transform.position;
        pos.x = spawnX;
        transform.position = pos;

    }

    private void CreatePool()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject pipe = Instantiate(pipePrefab);
            pipe.SetActive(false);

            PipeController pipeController = pipe.GetComponent<PipeController>();
            pipeController.Initialize(this);

            pipePool.Enqueue(pipeController);
            allPipes.Add(pipeController);

        }
    }

    private void SpawnPipe()
    {
        if (pipePool.Count == 0) return;

        PipeController pipe = pipePool.Dequeue();
        float randomY = Random.Range(-heightOffset, heightOffset);
        pipe.transform.position = transform.position + new Vector3(0, randomY, 0);
        pipe.gameObject.SetActive(true);

    }

    public void ReturnPool(PipeController pipe)
    {
        pipe.gameObject.SetActive(false);
        pipePool.Enqueue(pipe);
    }

    public void ResetSpawn() { 
      
        timer = 0f;
        pipePool.Clear();

        foreach (PipeController pipe in allPipes)
        {
            pipe.gameObject.SetActive(false);
            pipePool.Enqueue(pipe);
        }

    }

}

