using UnityEngine;

public class CharacterSheet : MonoBehaviour
{
    [Header("Character Info")]
    public string characterName = "Tav";

    [Header("Combat Stats")]
    public int proficiencyBonus = 2;
    public bool finesseWeapon = false;

    [Range(-5, 5)]
    public int STR = 3;

    [Range(-5, 5)]
    public int DEX = 1;

    void Start()
    {
        // Part 1: Determine hit modifier
        int abilityModUsed;

        if (!finesseWeapon)
        {
            abilityModUsed = STR;
        }
        else
        {
            abilityModUsed = Mathf.Max(STR, DEX);
        }

        int hitModifier = abilityModUsed + proficiencyBonus;

        // Bonus: Add "+" sign if positive
        string hitModText = hitModifier >= 0 ? $"+{hitModifier}" : hitModifier.ToString();

        Debug.Log($"{characterName}'s hit modifier is {hitModText}");

        // Part 2: Random enemy AC + random D20 roll
        int enemyAC = Random.Range(10, 21);
        int d20Roll = Random.Range(1, 21);

        Debug.Log($"Enemy AC is {enemyAC}");
        Debug.Log($"{characterName} rolled a {d20Roll}");

        int totalAttack = d20Roll + hitModifier;

        if (totalAttack >= enemyAC)
        {
            Debug.Log("Enemy is hit!");
        }
        else
        {
            Debug.Log("Enemy is missed!");
        }
    }
}