using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public enum Quality { Common, Rare, Epic, Legendary }

[CreateAssetMenu]
public class Weapon : ScriptableObject
{
    public string WeaponName;
    public Quality Quality;
    public float damage;
    public float attackSpeed;
    public Color color;
    public Weapon nextWeapon;
    public Sprite icon;
    public ProjectileType projectileType;
}
