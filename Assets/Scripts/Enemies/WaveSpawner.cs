using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName = "Oleada";
        public GameObject[] enemyPrefabs;
        public int enemyCount = 5;
        public float spawnInterval = 1.5f;
        public float tankRatio = 0f;
    }

    [Header("Oleadas")]
    public Wave[] waves;
    public int currentWaveIndex = 0;

    [Header("Puntos de spawn")]
    public Transform[] spawnPoints;

    [Header("Configuracion")]
    public float timeBetweenWaves = 5f;
    public bool autoStart = true;

    [Header("Audio")]
    public AudioSource musicaCombate;
    public AudioSource musicaAmbiente;

    private bool isSpawning = false;

    public static event System.Action<int, int> OnWaveChanged;
    public static event System.Action<float> OnCountdownChanged;
    public static event System.Action OnAllWavesCompleted;

    void Start()
    {
        if (autoStart) StartCoroutine(StartNextWave());
    }

    public void TriggerNextWave()
    {
        if (!isSpawning) StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        if (currentWaveIndex >= waves.Length)
        {
            if (musicaCombate != null) musicaCombate.Stop();
            if (musicaAmbiente != null) musicaAmbiente.Play();
            OnAllWavesCompleted?.Invoke();
            // NO llamar OnVictory aqui
            // La victoria se activa cuando el nucleo este reparado al 100%
            yield break;
        }

        if (musicaCombate != null) musicaCombate.Stop();
        if (musicaAmbiente != null && !musicaAmbiente.isPlaying) musicaAmbiente.Play();

        float countdown = timeBetweenWaves;
        while (countdown > 0)
        {
            OnCountdownChanged?.Invoke(countdown);
            yield return new WaitForSeconds(1f);
            countdown--;
        }

        if (musicaAmbiente != null) musicaAmbiente.Stop();
        if (musicaCombate != null) musicaCombate.Play();

        Wave wave = waves[currentWaveIndex];
        OnWaveChanged?.Invoke(currentWaveIndex + 1, waves.Length);
        isSpawning = true;

        for (int i = 0; i < wave.enemyCount; i++)
        {
            SpawnEnemy(wave);
            yield return new WaitForSeconds(wave.spawnInterval);
        }

        isSpawning = false;
        currentWaveIndex++;

        yield return new WaitUntil(() => GameObject.FindGameObjectsWithTag("Enemy").Length == 0);
        StartCoroutine(StartNextWave());
    }

    void SpawnEnemy(Wave wave)
    {
        if (spawnPoints.Length == 0 || wave.enemyPrefabs.Length == 0) return;

        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject prefabToSpawn;
        if (wave.enemyPrefabs.Length > 1 && Random.value < wave.tankRatio)
            prefabToSpawn = wave.enemyPrefabs[1];
        else
            prefabToSpawn = wave.enemyPrefabs[0];

        Instantiate(prefabToSpawn, spawnPoint.position, Quaternion.identity);
    }

    [ContextMenu("Forzar siguiente oleada")]
    public void ForceNextWave()
    {
        StopAllCoroutines();
        isSpawning = false;
        StartCoroutine(StartNextWave());
    }
}