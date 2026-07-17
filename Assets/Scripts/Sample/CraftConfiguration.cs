using UnityEngine;
using System;

[CreateAssetMenu(fileName = "CraftConfiguration", menuName = "Scriptable Objects/CraftConfiguration")]
public class CraftConfiguration : ScriptableObject
{
    public Recipe[] recipes;
    [Serializable]
    public class Recipe
    {
        public Entry[] entries;
        public CraftItem output;
    }
    [Serializable]
    public struct Entry
    {
        public CraftItem item;
        public int count;
    }
    
}
