
using UnityEngine;

public class PipeController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 1f;

    [SerializeField] private float hideXPosition = -10f;

    private PipeSpawn spawn;

    private ScoreZone scoreZone;


    void Awake()
    {
        scoreZone = GetComponentInChildren<ScoreZone>();
    }

    void OnEnable()
    {
        scoreZone.ResetScoreZone();
    }
    public void Initialize(PipeSpawn pipeSpawn)
   {
       spawn = pipeSpawn;

    }

    private void Update()
    {
        if (GameManager.Instance.GameState != GameState.Playing) return;

        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < hideXPosition)
        {
           spawn.ReturnPool(this);
        }
    }
}   
