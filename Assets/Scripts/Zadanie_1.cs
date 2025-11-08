using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class Zadanie_1 : MonoBehaviour
{
    List<Vector3> positions = new List<Vector3>();
    public float delay = 3.0f;
    int objectCounter = 0;
    // obiekt do generowania
    public GameObject block;            // prefabrykat kostki
    public int blockLimit = 10;         // liczba kostek do wygenerowania - ustawienie w Inspektorze
    int blockLimitClamp;            // ograniczenie liczby kostek do obszaru płaszczyzny
    Renderer planeRenderer;         // renderer płaszczyzny - dane bounds
    public List<Material> objectMaterials = new List<Material>();       // lista materiałów - podłączenie 5 różnych w Inspektorze
    System.Random random = new System.Random();         // systemowy generator liczb losowych
    GameObject blockInstant;        // instancja bieżącej kostki uzyskanej z prefabrykatu
    
    void Start()
    {
        // pobierz Renderer obiektu, do którego dołączony jest ten skrypt
        planeRenderer = GetComponent<Renderer>();

        // zakresy współrzędnych całkowitych na osi x i na osi z zawartych na płaszczyźnie - siatka do pozycjonowania kostek
        Vector2Int zakres_x = new Vector2Int((int)Math.Ceiling(planeRenderer.bounds.min.x), (int)Math.Floor(planeRenderer.bounds.max.x));
        Vector2Int zakres_z = new Vector2Int((int)Math.Ceiling(planeRenderer.bounds.min.z), (int)Math.Floor(planeRenderer.bounds.max.z));

        // ograniczenie dopuszczalnej liczby kostek do węższego z zakresów - osi x lub osi z
        blockLimitClamp = Math.Clamp(blockLimit, 1, Math.Min(zakres_x.y - zakres_x.x + 1, zakres_z.y - zakres_z.x + 1));

        // w momecie uruchomienia generuje ustaloną liczbę kostek w losowych miejscach
        List<int> pozycje_x = new List<int>(Enumerable.Range(zakres_x.x, zakres_x.y - zakres_x.x + 1).OrderBy(x => Guid.NewGuid()).Take(blockLimitClamp));
        List<int> pozycje_z = new List<int>(Enumerable.Range(zakres_z.x, zakres_z.y - zakres_z.x + 1).OrderBy(x => Guid.NewGuid()).Take(blockLimitClamp));

        for (int i = 0; i < blockLimitClamp; i++)
        {
            this.positions.Add(new Vector3(pozycje_x[i], 0.5f, pozycje_z[i]));
        }
        foreach (Vector3 elem in positions)
        {
            Debug.Log(elem);
        }

        // uruchamiamy coroutine
        StartCoroutine(GenerujObiekt());
    }

    void Update()
    {
    }

    IEnumerator GenerujObiekt()
    {
        Debug.Log("wywołano coroutine GenerujObiekt");

        // utworzenie zmiennej obiektowej dla bieżącej kostki
        blockInstant = new GameObject();
        
        foreach (Vector3 pos in positions)
        {
            // przypisanie tworzonej bieżącej kostki do zmiennej obiektowej
            blockInstant = Instantiate(this.block, this.positions.ElementAt(this.objectCounter++), Quaternion.identity);
            // Instantiate(this.block, pos, Quaternion.identity);

            // ustawienie materiału dla bieżącej kostki - losowo z listy materiałów
            blockInstant.GetComponent<Renderer>().material = objectMaterials[random.Next(objectMaterials.Count)];

            yield return new WaitForSeconds(this.delay);
        }
        // zatrzymujemy coroutine
        StopCoroutine(GenerujObiekt());
    }
}
