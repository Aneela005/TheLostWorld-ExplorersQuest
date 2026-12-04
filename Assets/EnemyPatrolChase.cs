using UnityEngine;

public class EnemyPatrolChase : MonoBehaviour
{
    public Vector3 pointA;
    public Vector3 pointB;
    public float patrolSpeed = 2.5f;
    public float chaseSpeed = 4.2f;
    public float detectRange = 6f;
    private Vector3 target;
    private Transform player;
    private float hitCooldown = 0f;

    void Start()
    {
        target = pointB;
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (hitCooldown > 0f) hitCooldown -= Time.deltaTime;

        if (player != null && Vector3.Distance(transform.position, player.position) < detectRange)
        {
            Vector3 lookPos = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.position = Vector3.MoveTowards(transform.position, lookPos, chaseSpeed * Time.deltaTime);
            if ((lookPos - transform.position).sqrMagnitude > 0.001f)
                transform.LookAt(lookPos);
        }
        else
        {
            Vector3 flatTarget = new Vector3(target.x, transform.position.y, target.z);
            transform.position = Vector3.MoveTowards(transform.position, flatTarget, patrolSpeed * Time.deltaTime);
            if ((flatTarget - transform.position).sqrMagnitude > 0.001f)
                transform.LookAt(flatTarget);
            if (Vector3.Distance(transform.position, flatTarget) < 0.3f)
                target = (target == pointA) ? pointB : pointA;
        }

        Terrain t = Terrain.activeTerrain;
        if (t != null)
        {
            Vector3 pos = transform.position;
            pos.y = t.SampleHeight(pos) + t.transform.position.y;
            transform.position = pos;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && hitCooldown <= 0f)
        {
            hitCooldown = 2f;
            GameManager.Instance.LoseLife();
        }
    }
}
