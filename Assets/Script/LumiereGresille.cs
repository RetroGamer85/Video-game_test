using UnityEngine;

// Fait grésiller une lumière : calme la plupart du temps, puis elle vacille quelques instants au hasard
public class LumiereGresille : MonoBehaviour
{
    public float intensiteNormale = 1.5f;
    public float pauseMin = 2f;     // attente minium entre deux grésillements
    public float pauseMax = 6f;     // attente maximum
    public float dureeGresillement = 0.4f; //durée d'un grésillement

    Light lumiere;
    float prochainGresillement; // quand le prochain commence
    float finGresillement; // quand celui en cours s'arrête

    void Start()
    {
        lumiere = GetComponent<Light>();
        prochainGresillement = Time.time + Random.Range(pauseMin, pauseMax);
    }

    void Update()
    {
        // C'est l'heure d'un nouveau grésillement ?
        if (Time.time >= prochainGresillement)
        {
            finGresillement = Time.time + dureeGresillement;
            prochainGresillement = Time.time + Random.Range(pauseMin, pauseMax);
        }

        if (Time.time < finGresillement)
        {
            // Pendant le grésillement : une chance sur deux d'être presque éteinte;
            lumiere.intensity = (Random.value < 0.5f) ? 0.1f : intensiteNormale;
        }
        else
        {
            lumiere.intensity = intensiteNormale;
        }
    }
}