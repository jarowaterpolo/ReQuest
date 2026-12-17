using System.Collections;
using UnityEngine;

public class QuestFunction : MonoBehaviour
{
    [SerializeField]
    private QuestPresenter questPresenter;
    [SerializeField]
    private Quest quest;
    [SerializeField]
    private Resource adventurers;

    public void ActivateQuest()
    {
        if (adventurers.value > 0)
        {
            adventurers.value--;
            StartCoroutine(RunQuest());
            //Debug.Log("start quest");
        }
    }

    private IEnumerator RunQuest()
    {
        Debug.Log($"an adventurer started the {quest.QuestName} and will be busy with it for {quest.QuestDuration} seconds");
        yield return new WaitForSeconds(quest.QuestDuration);

        var randomNum = Random.Range(0, 100);
        if (randomNum >= quest.DieChance)
        {
            adventurers.value++;
            quest.GetReward();
        }
        //Debug.Log("quest done");
        Destroy(questPresenter.gameObject);
    }
}
