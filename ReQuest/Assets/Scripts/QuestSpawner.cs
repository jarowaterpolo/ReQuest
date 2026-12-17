using System.Collections;
using UnityEngine;

public class QuestSpawner : MonoBehaviour
{
    [SerializeField]
    private float spawnDelay = 1;
    [SerializeField]
    private int maxQuests = 4;
    [SerializeField]
    private RarityChances rarityChances = new RarityChances { legendaryChance = 0, epicChance = 10, rareChance = 20, uncommonChance = 30 };

    [SerializeField]
    private QuestPresenter commonQuest;
    [SerializeField]
    private QuestPresenter uncommonQuest;
    [SerializeField]
    private QuestPresenter rareQuest;
    [SerializeField]
    private QuestPresenter epicQuest;

    void Start()
    {
        StartCoroutine(SpawnQuests());
    }

    IEnumerator SpawnQuests()
    {
        yield return new WaitForSeconds(spawnDelay);

        if (transform.childCount < maxQuests)
        {
            var rarity = Calculator.RollRarity(rarityChances.legendaryChance, rarityChances.epicChance, rarityChances.rareChance, rarityChances.uncommonChance);

            switch (rarity)
            {
                case "Epic":
                    Instantiate(epicQuest, transform);
                    break;

                case "Rare":
                    Instantiate(rareQuest, transform);
                    break;

                case "Uncommon":
                    Instantiate(uncommonQuest, transform);
                    break;

                case "Common":
                    Instantiate(commonQuest, transform);
                    break;
            }
        }
        StartCoroutine(SpawnQuests());
    }
}
