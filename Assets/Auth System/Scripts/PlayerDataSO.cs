using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "ScriptableObjects/PlayerDataSO", order = 1)]
public class PlayerDataSO : ScriptableObject
{
    public PlayerData playerData;
}

[System.Serializable]
public class PlayerData
{
    public string userId;
    public string userName;
    public string email;
    public List<Sprite> profilePics;
}