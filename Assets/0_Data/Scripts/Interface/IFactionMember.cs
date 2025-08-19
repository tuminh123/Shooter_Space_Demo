using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public enum Faction
{
    Ally,
    Enemy,
    Neutral
}
public interface IFactionMember
{
    public Faction GetFaction();
}
