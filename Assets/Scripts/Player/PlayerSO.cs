using UnityEngine;


[CreateAssetMenu(fileName = "PlayerSO", menuName = "ScriptableObjects/Player/PlayerSO")]
public class PlayerSO : ScriptableObject
{

    public int MaxHealth;
    public int Armor;
    public int Force;

}
