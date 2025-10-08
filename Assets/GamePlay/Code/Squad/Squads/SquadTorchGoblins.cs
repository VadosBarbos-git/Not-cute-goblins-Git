
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class SquadTorchGoblins : SquadAi
{

    void OnEnable()
    {
        StartCoroutine(AttackGroupOrBuild());
        VoiceSound(30);
    }
    IEnumerator AttackGroupOrBuild()
    {
        yield return new WaitForSeconds(0.5f);
        float modx = UnityEngine.Random.Range(-8, 8);
        float mody = UnityEngine.Random.Range(-8, 8);
        Vector3 pos = new Vector3(transform.position.x + modx, transform.position.y + mody, 0);
        MoveToPoint(pos);
        yield return new WaitForSeconds(UnityEngine.Random.Range(3, 5));
        while (true)
        {
            yield return null;
            yield return new WaitForSeconds(UnityEngine.Random.Range(3, 5));
            for (var i = 0; i < _AiUnits.Count; i++)
            {
                if (!_AiUnits[i].unitMain.State.IMoving)
                {
                    if (gameMain.home != null)
                        MoveToPointOneByOneIFYouCantAttack(gameMain.home.transform.position);
                    break;
                }
            }
            yield return null;
        }
    }
    private void OnDestroy()
    {
        StopAllCoroutines();
    }
    public override void MoveToPoint(Vector2 point)
    {

        base.MoveToPoint(point);
    }
    public override void MoveToPointOneByOneIFYouCantAttack(Vector2 point)
    {
        VoiceSound(600);
        base.MoveToPointOneByOneIFYouCantAttack(point);
    }
    private void VoiceSound(float chance)
    {
        if (MainAudio == null)
        {
            MainAudio = GameObject.FindGameObjectWithTag("MainAudioController").GetComponent<MainAudioController>();
        }
        if (MyAudio == null)
        {
            MyAudio = GetComponent<AudioSource>();
        }
        if (!MainAudioController.PlayEfects) return;
        List<AudioClip> CurentVoises = MainAudio.VoiceGoblins;
        if (CurentVoises.Count > 0 && Random.Range(1, chance) < 10)
        {
            int index = Random.Range(0, CurentVoises.Count);
            MyAudio.PlayOneShot(CurentVoises[index]);
        }
    }
}


