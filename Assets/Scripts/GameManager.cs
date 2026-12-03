using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [SerializeField] TankController blueTank;
    [SerializeField] TankController redTank;
    [SerializeField] MazeGenerator mazeGenerator;
    [SerializeField] float roundDelay;
    [SerializeField] int winningScore;

    private int blueScore;
    private int redScore;
    private bool RIP;
    private Vector2 spawnPos;
    private float spawnRot;
    private List<BulletController> bullets = new List<BulletController>();

    public void TankHit(TankController tank, GameObject tankObject)
    {
        if (RIP)
        {
            if (tank == blueTank)
            {
                redScore += 1;
            }
            else if (tank == redTank)
            {
                blueScore += 1;
            }
            EndRound();
        }
    }

    public void RegisterBullet(BulletController bullet)
    {
        bullets.Add(bullet);
    }

    public void UnregisterBullet(BulletController bullet)
    {
        bullets.Remove(bullet);
    }

    private void BeginRound()
    {
        foreach (BulletController bullet in new List<BulletController>(bullets))
        {
            bullet.Die();
        }

        mazeGenerator.wallGen();

        spawnPos = new Vector2(Random.Range(2, 5) * 2, Random.Range(-2, 3) * 2);
        spawnRot = Random.Range(0, 360);
        blueTank.TankSpawn(spawnPos, spawnRot);

        spawnPos = new Vector2(Random.Range(2, 5) * -2, Random.Range(-2, 3) * 2);
        spawnRot = Random.Range(0, 360);
        redTank.TankSpawn(spawnPos, spawnRot);

        RIP = true;
    }

    private void EndRound()
    {
        RIP = false;
        Debug.Log("Score: " + blueScore + " " + redScore);
        Invoke("BeginRound", roundDelay);
    }

    void Start()
    {
        BeginRound();
    }
}
