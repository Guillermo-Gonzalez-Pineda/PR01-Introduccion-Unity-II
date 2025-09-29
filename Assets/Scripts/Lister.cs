using UnityEngine;

public class Lister : MonoBehaviour
{
    // Lista de etiquetas que queremos mostrar
    private string[] tags = { "Terreno", "Arbol", "Esfera_Dorada", "Personaje", "Edificio", "Cilindro" };

    void Start()
    {
        foreach (string tag in tags)
        {
            // Busca todos los objetos que tengan esta etiqueta
            GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);

            foreach (GameObject go in objs)
            {
                Vector3 pos = go.transform.position;
                Debug.Log($"Objeto: {go.name} | Tag: {go.tag} | Posición: {pos}");
            }
        }
    }
}
