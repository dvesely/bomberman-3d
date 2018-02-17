using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class SingleGameController : MonoBehaviour
{
    public static SingleGameController Singleton { get { return _singleton; } }

    private static SingleGameController _singleton;

    public int rows;
    public int columns;
    public int waveTime = 30;
    public PickUpController[] pickUps;
    public int sumWaves = 10;
    public Text gameTimeText { get; private set; }

    private GamePlayer player;
    private GameObject enemyPrefab;
    private Transform[] enemySpawns;///all transforms with tagname EnemySpawn    
    private float currentWaveTime;
    private Text waveTimeText;
    private float gameTime;
    private int waveCount;
    private Text waveCountText;
    private float waveDelay;    

    // Use this for initialization
    void Awake()
    {
        print("Single game controller");

        Utils.CreateSingleton(ref _singleton, this, true);

        enemyPrefab = Prefab.Load("Enemy 1");
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<GamePlayer>();
        enemySpawns = FindSpawns();
        waveTimeText = GameObject.Find("textWave").GetComponent<Text>();
        gameTimeText = GameObject.Find("gameTime").GetComponent<Text>();
        waveCountText = GameObject.Find("TextWaveCount").GetComponent<Text>();
        PickUpController.FillContainer(pickUps);

        if (!player)
        {
            Debug.LogError("Player have to be in scene.");
        }

        FieldController.CreateFields(rows, columns);
        currentWaveTime = waveTime;
    }

    void OnGUI()
    {
        //time
        gameTimeText.text = ToTime(gameTime);

        //waves
        if (currentWaveTime < 0 && waveCount < sumWaves)
        {
            SpawnWaves();
        }
        if (waveCount == sumWaves)
        {
            waveTimeText.text = "END";
        }
        else
        {
            waveCountText.text = waveCount + " / " + sumWaves;//wave count
            waveTimeText.text = ToTime(currentWaveTime);//wave time
        }
    }

    // Update is called once per frame
    void Update()
    {

        throw new System.NotImplementedException();
    }

    private Transform[] FindSpawns()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag("EnemySpawn");
        Transform[] transforms = new Transform[objects.Length];
        for (int i = 0; i < objects.Length; i++)
        {
            transforms[i] = objects[i].transform;
        }
        return transforms;
    }

    private void SpawnWaves()
    {
        waveCount++;
        foreach (Transform spawn in enemySpawns)
        {
            Instantiate(enemyPrefab, spawn.position, spawn.rotation);
        }
        if (waveCount < sumWaves)
        {
            waveDelay = 0;
            currentWaveTime = waveTime;
        }
    }

    private static string ToTime(float timestamp)
    {
        float minutes = Mathf.Floor(timestamp / 60);
        float seconds = (timestamp % 60);

        return minutes.ToString("0") + ":" + seconds.ToString("00");
    }
}
