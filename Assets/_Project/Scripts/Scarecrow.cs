using System.Collections;
using UnityEngine;

public class Scarecrow : Enemy
{
    protected override void Move()
    {

    }

    protected override void Die()
    {
        Debug.Log($"{name}: HP 다시 채움");
        hp = maxHP;
    }
}
