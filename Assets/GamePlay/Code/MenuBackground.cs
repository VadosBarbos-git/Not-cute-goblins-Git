using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuBackground : MonoBehaviour
{
    public Transform posSpawn;
    public GameObject SquadeTorchGoblins;
    public Transform PoinGo;
    private List<SquadTorchGoblins> Goblins = new();
    void Start()
    {
        StartCoroutine(Spawn());
    }
    IEnumerator Spawn()
    {
        while (true)
        {
            GameObject obj = Instantiate(SquadeTorchGoblins, posSpawn.position, Quaternion.identity);
            obj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            yield return new WaitForSeconds(1);
            SquadTorchGoblins d = obj.GetComponent<SquadTorchGoblins>();
            Goblins.Add(d);
            foreach (var item in Goblins)
            {
                if (item != null)
                    item.MoveToPoint(PoinGo.position);
            }
            yield return new WaitForSeconds(8);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
